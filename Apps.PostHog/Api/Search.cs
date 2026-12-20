using System.Globalization;
using System.Text.Json;
using Apps.PostHog.Models;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.PostHog.Api;

internal record Cursor(string Project, string Query, DateTime Until, DateTime? From, string[] Domains,
    bool InternalExcluded, string After = "", DateTime? Received = null)
{
    public static Cursor Start(string project, string query, UserFilters input, DateTime? from, DateTime until)
    {
        var normalized = (input.Domains ?? []).Select(d => d.Trim().TrimStart('@').ToLowerInvariant()).Distinct().Order().ToArray();
        if (normalized.Any(d => Uri.CheckHostName(d) != UriHostNameType.Dns))
            throw new PluginMisconfigurationException("Enter email domains such as example.com.");

        return new(project, query, until, from?.ToUniversalTime(), normalized, input.ExcludeInternal ?? true);
    }

    public Cursor Resume(SearchRequest input, UserFilters filters)
    {
        if (string.IsNullOrEmpty(input.ContinuationToken))
            return this;

        try
        {
            var previous = JsonSerializer.Deserialize<Cursor>(Convert.FromBase64String(input.ContinuationToken));
            if (previous is { Domains: not null, After.Length: > 0 } && previous.Project == Project &&
                (previous.Query == Query || input is SearchOrganizationActivityRequest { HideEmpty: null } &&
                 previous.Query is "organizations" or "organizations-include-empty") &&
                (From == null || previous.From == From) &&
                (filters.Domains == null || previous.Domains.SequenceEqual(Domains)) &&
                (filters.ExcludeInternal == null || previous.InternalExcluded == InternalExcluded))
                return previous;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            throw new PluginMisconfigurationException("Enter a valid continuation token from this action.");
        }

        throw new PluginMisconfigurationException("Use the original search settings with this continuation token.");
    }

    public object Body(int size)
    {
        static string Stamp(DateTime time) => time.ToString("yyyy-MM-dd HH:mm:ss.ffffff", CultureInfo.InvariantCulture);
        using var stream = typeof(Cursor).Assembly.GetManifestResourceStream($"Apps.PostHog.Queries.{Query}.sql")!;
        using var reader = new StreamReader(stream);
        var lines = reader.ReadToEnd().Split('\n');
        var values = new Dictionary<string, object>
        {
            ["env"] = "production",
            ["until"] = Stamp(Until),
            ["limit"] = size + 1
        };
        if (Query == "latest-recommendations")
        {
            values["feedback"] = "$mcp_feedback";
            values["limit"] = size;
        }
        else if (Query == "recommendations")
        {
            values["feedback"] = "$mcp_feedback";
            values["afterTime"] = Stamp(Received ?? From ?? DateTime.UnixEpoch);
            values["afterId"] = After;
        }
        else
        {
            values["after"] = After;
            values["since"] = Stamp(Until.AddDays(-30));
            values["mcp"] = "$mcp_tool_call";
            values["act0"] = "$pageview";
            values["act1"] = "$screen";
            values["act2"] = "$mcp_tool_call";
            if (From.HasValue)
                values["activityFrom"] = Stamp(From.Value);
            else
                lines = lines.Where(l => !l.Contains("{activityFrom}")).ToArray();
        }

        if (Domains.Length == 0)
            lines = lines.Where(l => !l.Contains("AND position(") && !l.Contains("{domain0}")).ToArray();

        var placeholders = new List<string>();
        for (int i = 0; i < Domains.Length; i++)
        {
            values[$"domain{i}"] = Domains[i];
            placeholders.Add($"{{domain{i}}}");
        }

        var sql = string.Join("\n", lines).Replace("{domain0}", string.Join(", ", placeholders));
        return new
        {
            name = $"Blackbird {Query}",
            query = new { kind = "HogQLQuery", query = sql, values, filters = new { filterTestAccounts = InternalExcluded } }
        };
    }
}

internal record Page<T>(List<T> Items, Cursor? Next);

internal class Search(Client client)
{
    public async Task<Page<T>> ReadPage<T>(Cursor cursor, Func<JsonElement, T> map)
    {
        var feedback = cursor.Query == "recommendations";
        int size = feedback ? 100 : 200;
        var rows = await client.Execute(cursor.Body(size));
        var items = rows.Take(size).Select(map).ToList();
        if (rows.Length <= size)
            return new(items, null);

        var last = rows[size - 1];
        var next = feedback
            ? cursor with { After = last[1].ToString(), Received = last[2].GetDateTime() }
            : cursor with { After = last[0].ToString() };
        return new(items, next);
    }

    public async Task<(List<T> Items, string? ContinuationToken)> All<T>(string query, SearchRequest input, UserFilters filters,
        DateTime? from, Func<JsonElement, T> map)
    {
        var cursor = Cursor.Start(client.Project, query, filters, from, DateTime.UtcNow).Resume(input, filters);
        var items = new List<T>();
        while (cursor != null)
        {
            try
            {
                var page = await ReadPage(cursor, map);
                items.AddRange(page.Items);
                cursor = page.Next;
            }
            catch (Exception ex) when (items.Count > 0 && ex is HttpRequestException or IOException)
            {
                return (items, Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(cursor)));
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException)
            {
                throw new PluginApplicationException("PostHog is temporarily unavailable. Retry the search later.");
            }
        }

        return (items, null);
    }
}

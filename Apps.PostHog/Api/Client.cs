using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Apps.PostHog.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Polly;
using Polly.Retry;

namespace Apps.PostHog.Api;

public class Client
{
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = Timeout.InfiniteTimeSpan };
    private readonly string token;
    private readonly string endpoint;
    public string Project { get; }
    private static readonly ResiliencePipeline Retry = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder().Handle<HttpRequestException>().Handle<IOException>(),
            MaxRetryAttempts = 2,
            Delay = TimeSpan.FromSeconds(1),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            DelayGenerator = args => new ValueTask<TimeSpan?>((args.Outcome.Exception as TransientError)?.Delay)
        }).Build();

    private sealed class TransientError(HttpResponseMessage response)
        : HttpRequestException($"PostHog returned {(int)response.StatusCode}. Try again later.")
    {
        public TimeSpan? Delay { get; } = response.Headers.RetryAfter?.Delta
            ?? response.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow;
    }

    internal async Task<JsonElement[]> Execute(object body, CancellationToken cancellationToken = default) =>
        await Retry.ExecuteAsync(async ct => await Send(body, ct), cancellationToken);

    public Client(IEnumerable<AuthenticationCredentialsProvider> credentials)
    {
        var values = credentials.ToDictionary(c => c.KeyName, c => c.Value.Trim());
        var region = values.GetValueOrDefault(CredsNames.Region)?.ToLowerInvariant();
        Project = values.GetValueOrDefault(CredsNames.Project) ?? "";
        token = values.GetValueOrDefault(CredsNames.Token) ?? "";
        if (region is not ("eu" or "us") || !long.TryParse(Project, out var id) || id <= 0 || token.Length == 0)
            throw new PluginMisconfigurationException("Enter EU or US, a numeric PostHog project ID and an API key.");

        endpoint = $"https://{region}.posthog.com/api/projects/{id}/query/";
    }

    private async Task<JsonElement[]> Send(object body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = JsonContent.Create(body) };
        request.Headers.Authorization = new("Bearer", token);
        using var response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized or HttpStatusCode.NotFound)
            throw new PluginMisconfigurationException("Check the PostHog region, project ID and API key with query:read access.");
        if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.RequestTimeout || (int)response.StatusCode >= 500)
            throw new TransientError(response);
        if (!response.IsSuccessStatusCode)
            throw new PluginApplicationException($"PostHog rejected the query (HTTP {(int)response.StatusCode}).");

        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var root = json.RootElement;
        if (root.TryGetProperty("error", out var error) && error.ValueKind != JsonValueKind.Null || !root.TryGetProperty("results", out var rows) || rows.ValueKind != JsonValueKind.Array)
            throw new PluginApplicationException("PostHog did not return a completed query result.");

        return rows.EnumerateArray().Select(row => row.Clone()).ToArray();
    }
}

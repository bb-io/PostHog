using Apps.PostHog.Api;
using Apps.PostHog.Models;
using Apps.PostHog.Models.Polling;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.PostHog.Events.Polling;

[PollingEventList("MCP feedback")]
public class RecommendationPollingList(InvocationContext context) : Invocable(context)
{
    [MultipleEvents]
    [PollingEvent("On MCP recommendation received", Description = "Starts a Flight for each new production feedback report.")]
    public async Task<PollingEventResponse<PollingMemory, List<McpRecommendationReceivedResponse>>> OnMcpRecommendationReceived(
        PollingEventRequest<PollingMemory> request, [PollingEventParameter] UserFilters input)
    {
        var now = DateTime.UtcNow;
        if (request.Memory is not { } memory)
            return new() { FlyBird = false, Memory = new() { Baseline = now, CompletedThrough = now } };

        var start = memory.CompletedThrough.AddHours(-1);
        if (start < memory.Baseline)
            start = memory.Baseline;

        var until = memory.PendingUntil ?? now;
        var cursor = Cursor.Start(Client.Project, "recommendations", input, start, until)
            with
        { After = memory.LastEventId, Received = memory.LastReceived };
        var page = await new Search(Client).ReadPage(cursor, row => Rows.Feedback<McpRecommendationReceivedResponse>(row, Client.Project));
        var recent = new Dictionary<string, DateTime>(memory.Recent);
        var result = new List<McpRecommendationReceivedResponse>();
        foreach (var item in page.Items)
        {
            if (!recent.ContainsKey(item.TicketKey))
                result.Add(item);

            recent[item.TicketKey] = item.ReceivedAt;
        }

        var completed = page.Next == null ? until : memory.CompletedThrough;
        return new()
        {
            FlyBird = result.Count > 0,
            Result = result.Count > 0 ? result : null,
            Memory = new()
            {
                Baseline = memory.Baseline,
                CompletedThrough = completed,
                PendingUntil = page.Next?.Until,
                LastReceived = page.Next?.Received,
                LastEventId = page.Next?.After ?? "",
                Recent = recent.Where(pair => pair.Value >= completed.AddHours(-1)).ToDictionary()
            }
        };
    }
}

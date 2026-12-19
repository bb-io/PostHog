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
        var previous = request.Memory?.LastPollingTime;
        var start = (previous ?? now).AddMinutes(-10);
        var cursor = Cursor.Start(Client.Project, "recommendations", input, start, now);
        var search = new Search(Client);
        var seen = new HashSet<string>(request.Memory?.Recent ?? []);
        var memory = new PollingMemory { LastPollingTime = now };
        var result = new List<McpRecommendationReceivedResponse>();

        // Seed the overlap on the first poll without emitting historical reports.
        while (cursor != null)
        {
            var page = await search.ReadPage(cursor, row => Rows.Feedback(row, Client.Project));
            foreach (var item in page.Items)
            {
                var ticketId = item.ReportId;
                if (previous.HasValue && seen.Add(ticketId))
                {
                    result.Add(new()
                    {
                        TicketId = ticketId,
                        UserId = item.UserId,
                        Summary = item.Summary
                    });
                }

                memory.Recent.Add(ticketId);
                if (result.Count == 100)
                {
                    memory.LastPollingTime = item.ReceivedAt;
                    break;
                }
            }

            if (result.Count == 100)
                break;

            cursor = page.Next;
        }

        return new()
        {
            FlyBird = result.Count > 0,
            Result = result.Count > 0 ? result : null,
            Memory = memory
        };
    }
}

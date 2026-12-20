using Apps.PostHog.Api;
using Apps.PostHog.Models;
using Apps.PostHog.Models.Polling;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.PostHog.Events.Polling;

[PollingEventList("Debug")]
public class DebugPollingList(InvocationContext context) : Invocable(context)
{
    [PollingEvent("On multiple items polled", "Repeats the two latest matching MCP recommendations every poll, one per Flight."),
     MultipleEvents]
    public async Task<PollingEventResponse<DebugPollingMemory, List<McpRecommendationReceivedResponse>>> OnMultipleItemsPolled(
        PollingEventRequest<DebugPollingMemory> request, [PollingEventParameter] UserFilters input)
    {
        var now = DateTime.UtcNow;
        var cursor = Cursor.Start(Client.Project, "latest-recommendations", input, null, now);
        var rows = await Client.Execute(cursor.Body(2));
        var items = rows.Select(row => new McpRecommendationReceivedResponse
        {
            TicketId = row[0].ToString(),
            UserId = row[1].ToString(),
            Summary = row[2].ToString()
        }).ToList();

        return new()
        {
            FlyBird = items.Count > 0,
            Memory = new DebugPollingMemory
            {
                LastPollingTime = now,
                Recent = items.Select(item => item.TicketId).ToList()
            },
            Result = items.Count > 0 ? items : null
        };
    }
}

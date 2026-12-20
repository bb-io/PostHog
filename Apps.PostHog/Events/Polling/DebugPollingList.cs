using Apps.PostHog.Models;
using Apps.PostHog.Models.Polling;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.PostHog.Events.Polling;

[PollingEventList("Debug")]
public class DebugPollingList(InvocationContext context) : Invocable(context)
{
    [PollingEvent("On multiple items polled", "Returns two test items on every poll, one per Flight."),
     MultipleEvents]
    public async Task<PollingEventResponse<DebugPollingMemory, List<MultipleEventItem>>> OnMultipleItemsPolled(
        PollingEventRequest<DebugPollingMemory> request, [PollingEventParameter] UserFilters input)
    {
        // Exercise asynchronous completion without calling PostHog or filtering synthetic items.
        await Task.Yield();

        var now = DateTime.UtcNow;
        var items = Enumerable.Range(1, 2)
            .Select(index => new MultipleEventItem
            {
                Id = $"{now:yyyyMMddHHmmssfff}-{index}",
                Text = $"Item {index} of 2",
                Index = index
            })
            .ToList();

        return new()
        {
            FlyBird = true,
            Memory = new DebugPollingMemory
            {
                LastPollingTime = now,
                Recent = items.Select(item => item.Id).ToList()
            },
            Result = items
        };
    }
}

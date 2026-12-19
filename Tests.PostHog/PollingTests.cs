using Apps.PostHog.Actions;
using Apps.PostHog.Events.Polling;
using Apps.PostHog.Models;
using Apps.PostHog.Models.Polling;
using Blackbird.Applications.Sdk.Common.Polling;
using Tests.PostHog.Base;

namespace Tests.PostHog;

[TestClass]
public class PollingTests : TestBase
{
    internal static RecommendationPollingList Polling { get; private set; } = null!;

    [ClassInitialize]
    public static void InitializePolling(TestContext _)
    {
        Polling = new RecommendationPollingList(CreateContext());
    }

    [TestMethod]
    public async Task Polling_PendingWindow_ResumesWithoutDuplicateEvents()
    {
        // Arrange
        var from = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var filters = new UserFilters { ExcludeInternal = false };
        var firstRequest = new PollingEventRequest<PollingMemory>
        {
            Memory = new() { Baseline = from, CompletedThrough = from }
        };

        // Act
        var first = await Polling.OnMcpRecommendationReceived(firstRequest, filters);
        var nextRequest = new PollingEventRequest<PollingMemory> { Memory = first.Memory };
        var second = await Polling.OnMcpRecommendationReceived(nextRequest, filters);

        // Assert
        Assert.IsNotNull(first.Result);
        Assert.IsNotNull(second.Result);
        Assert.IsNotEmpty(first.Result);
        Assert.IsNotEmpty(second.Result);

        var firstIds = first.Result.Select(r => r.EventId);
        Assert.IsEmpty(second.Result.Select(r => r.EventId).Intersect(firstIds));
    }

    [TestMethod]
    public async Task Polling_OverlappingWindow_SuppressesPreviouslyEmittedReports()
    {
        // Arrange
        var filters = new UserFilters();
        var searchInput = new SearchMcpRecommendationsRequest();
        var reports = await new Actions(Context).Recommendations(searchInput, filters);
        var last = reports.Items.Last();
        var memory = new PollingMemory
        {
            Baseline = last.ReceivedAt,
            CompletedThrough = last.ReceivedAt.AddSeconds(1),
            Recent = new() { [last.TicketKey] = last.ReceivedAt }
        };

        var request = new PollingEventRequest<PollingMemory> { Memory = memory };

        // Act
        var response = await Polling.OnMcpRecommendationReceived(request, filters);

        // Assert
        Assert.DoesNotContain(last.TicketKey, response.Result?.Select(r => r.TicketKey) ?? []);
    }
}

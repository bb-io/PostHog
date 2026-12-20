using Apps.PostHog.Actions;
using Apps.PostHog.Events.Polling;
using Apps.PostHog.Models;
using Apps.PostHog.Models.Polling;
using Blackbird.Applications.Sdk.Common.Polling;
using Tests.PostHog.Base;

namespace Tests.PostHog;

[TestClass]
public class DebugPollingTests : TestBase
{
    [TestMethod]
    public async Task DebugPoll_ReturnsLatestRecommendationsInMainEventFormat()
    {
        // Arrange
        var polling = new DebugPollingList(Context);
        var filters = new UserFilters { ExcludeInternal = false, Domains = ["example.invalid"] };
        var request = new PollingEventRequest<DebugPollingMemory>();
        var input = new SearchMcpRecommendationsRequest();
        var reports = await new Actions(Context).Recommendations(input, filters);
        var expected = reports.Items.AsEnumerable().Reverse().Take(2)
            .Select(report => (report.ReportId, report.UserId, report.Summary)).ToArray();

        // Act
        var response = await polling.OnMultipleItemsPolled(request, filters);

        // Assert
        Assert.IsNotNull(response.Result);
        CollectionAssert.AreEqual(expected, response.Result.Select(item => (item.TicketId, item.UserId, item.Summary)).ToArray());
    }
}

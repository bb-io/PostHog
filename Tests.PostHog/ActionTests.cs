using Apps.PostHog.Actions;
using Apps.PostHog.Models;
using Tests.PostHog.Base;

[assembly: DoNotParallelize]

namespace Tests.PostHog;

[TestClass]
public class ActionTests : TestBase
{
    internal static Actions Actions { get; private set; } = null!;

    [ClassInitialize]
    public static void InitializeActions(TestContext _)
    {
        Actions = new Actions(CreateContext());
    }

    [TestMethod]
    public async Task Recommendations_AllSources_FetchesBeyondFirstPage()
    {
        // Arrange
        var input = new SearchMcpRecommendationsRequest();
        var filters = new UserFilters { ExcludeInternal = false };

        // Act
        var result = await Actions.Recommendations(input, filters);

        // Assert
        Assert.IsGreaterThan(100, result.Items.Select(r => r.EventId).Distinct().Count());
    }

    [TestMethod]
    public async Task Recommendations_ExcludedDomain_FiltersEmails()
    {
        // Arrange
        var input = new SearchMcpRecommendationsRequest();
        var filters = new UserFilters { ExcludeInternal = false, Domains = ["@BLACKBIRD.IO", "example.invalid"] };

        // Act
        var result = await Actions.Recommendations(input, filters);

        // Assert
        Assert.IsNotEmpty(result.Items);
        Assert.IsEmpty(result.Items.Where(r => r.Email.EndsWith("@blackbird.io", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task Users_ActivityFrom_SelectsActiveUsers()
    {
        // Arrange
        var filters = new UserFilters();
        var from = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);
        var input = new SearchUserActivityRequest() {
            ActivityFrom = from
        };

        // Act
        var result = await Actions.Users(input, filters);

        // Assert
        Assert.IsNotEmpty(result.Items);
        Assert.IsEmpty(result.Items.Where(u => u.LastActivity is null || u.LastActivity < from));
    }

    [TestMethod]
    public async Task Users_FullRefresh_NoContinuation()
    {
        // Arrange
        var filters = new UserFilters();
        var input = new SearchUserActivityRequest();

        // Act
        var result = await Actions.Users(input, filters);

        // Assert
        Assert.IsNull(result.ContinuationToken);
    }

    [TestMethod]
    public async Task Users_NoExclusions_IncludesBlackbirdAccounts()
    {
        // Arrange
        var input = new SearchUserActivityRequest();
        var filters = new UserFilters { ExcludeInternal = false };

        // Act
        var result = await Actions.Users(input, filters);

        // Assert
        Assert.IsNotEmpty(result.Items.Where(u => u.Email.EndsWith("@blackbird.io", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task Organizations_ExplicitDomainExclusion_ReducesToolCalls()
    {
        // Arrange
        var unfiltered = new UserFilters { ExcludeInternal = false };
        var input = new SearchOrganizationActivityRequest();
        var filters = new UserFilters { ExcludeInternal = false, Domains = ["blackbird.io"] };
        var baseline = await Actions.Organizations(input, unfiltered);

        // Act
        var result = await Actions.Organizations(input, filters);

        // Assert
        Assert.IsLessThan(baseline.Items.Sum(o => o.TotalCalls), result.Items.Sum(o => o.TotalCalls));
    }

    [TestMethod]
    public async Task Organizations_Defaults_OnlyEligibleContributors()
    {
        // Arrange
        var filters = new UserFilters();
        var input = new SearchOrganizationActivityRequest();

        // Act
        var result = await Actions.Organizations(input, filters);

        // Assert
        Assert.IsNotEmpty(result.Items);
        Assert.IsPositive(result.Items.Min(o => o.EligibleUsers));
    }

    [TestMethod]
    public async Task Organizations_IncludeEmpty_ReturnsOrganizationsWithoutContributors()
    {
        // Arrange
        var filters = new UserFilters();
        var input = new SearchOrganizationActivityRequest { HideEmpty = false };

        // Act
        var result = await Actions.Organizations(input, filters);

        // Assert
        Assert.Contains(0L, result.Items.Select(o => o.EligibleUsers));
    }

    [TestMethod]
    public async Task Recommendations_ReceivedFrom_UsesInclusiveReceiptDate()
    {
        // Arrange
        var filters = new UserFilters();
        var searchInput = new SearchMcpRecommendationsRequest();
        var reports = await Actions.Recommendations(searchInput, filters);
        var boundary = reports.Items[reports.RecommendationsFound / 2];
        var input = new SearchMcpRecommendationsRequest { ReceivedFrom = boundary.ReceivedAt };

        // Act
        var result = await Actions.Recommendations(input, filters);

        // Assert
        Assert.IsNotEmpty(result.Items);
        Assert.AreEqual(boundary.ReceivedAt, result.Items[0].ReceivedAt);
    }
}

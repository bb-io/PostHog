using Apps.PostHog.Api;
using Apps.PostHog.Models;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.PostHog.Actions;

[ActionList("Product analytics")]
public class Actions(InvocationContext context) : Invocable(context)
{
    [Action("Search MCP recommendations", Description = "Find production feedback from users and agents by receipt date.")]
    public Task<SearchMcpRecommendationsResponse> Recommendations(
        [ActionParameter] SearchMcpRecommendationsRequest input,
        [ActionParameter] UserFilters filters)
    {
        return new Search(Client).All<Recommendation, SearchMcpRecommendationsResponse>(
            "recommendations",
            input,
            filters,
            input.ReceivedFrom,
            row => Rows.Feedback<Recommendation>(row, Client.Project));
    }

    [Action("Search user activity", Description = "Find users active since a date and return their rolling and lifetime metrics.")]
    public Task<SearchUserActivityResponse> Users(
        [ActionParameter] SearchUserActivityRequest input,
        [ActionParameter] UserFilters filters)
    {
        return new Search(Client).All<UserActivity, SearchUserActivityResponse>(
            "users",
            input,
            filters,
            input.ActivityFrom,
            Rows.User);
    }

    [Action("Search organization activity", Description = "See product usage and MCP tool calls by organization.")]
    public Task<SearchOrganizationActivityResponse> Organizations(
        [ActionParameter] SearchOrganizationActivityRequest input,
        [ActionParameter] UserFilters filters)
    {
        return new Search(Client).All<OrganizationActivity, SearchOrganizationActivityResponse>(
            input.HideEmpty == false ? "organizations-include-empty" : "organizations",
            input,
            filters,
            input.ActivityFrom,
            Rows.Organization);
    }
}

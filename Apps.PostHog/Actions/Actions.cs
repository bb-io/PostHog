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
    public async Task<SearchMcpRecommendationsResponse> Recommendations(
        [ActionParameter] SearchMcpRecommendationsRequest input,
        [ActionParameter] UserFilters filters)
    {
        var result = await new Search(Client).All(
            "recommendations",
            input,
            filters,
            input.ReceivedFrom,
            row => Rows.Feedback(row, Client.Project));

        return new() { Items = result.Items, ContinuationToken = result.ContinuationToken };
    }

    [Action("Search user activity", Description = "Find users active since a date and return their rolling and lifetime metrics.")]
    public async Task<SearchUserActivityResponse> Users(
        [ActionParameter] SearchUserActivityRequest input,
        [ActionParameter] UserFilters filters)
    {
        var result = await new Search(Client).All(
            "users",
            input,
            filters,
            input.ActivityFrom,
            Rows.User);

        return new() { Items = result.Items, ContinuationToken = result.ContinuationToken };
    }

    [Action("Search organization activity", Description = "See product usage and MCP tool calls by organization.")]
    public async Task<SearchOrganizationActivityResponse> Organizations(
        [ActionParameter] SearchOrganizationActivityRequest input,
        [ActionParameter] UserFilters filters)
    {
        var result = await new Search(Client).All(
            input.HideEmpty == false ? "organizations-include-empty" : "organizations",
            input,
            filters,
            input.ActivityFrom,
            Rows.Organization);

        return new() { Items = result.Items, ContinuationToken = result.ContinuationToken };
    }
}

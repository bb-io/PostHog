using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchOrganizationActivityResponse
{
    [Display("Organizations")]
    public List<OrganizationActivity> Items { get; set; } = [];

    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }

    [Display("Organizations found")]
    public int OrganizationsFound => Items.Count;

    [Display("Organization IDs")]
    public List<string> OrganizationIds => Items.Select(o => o.OrganizationId).ToList();
}

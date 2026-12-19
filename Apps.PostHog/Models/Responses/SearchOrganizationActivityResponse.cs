using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchOrganizationActivityResponse : SearchResult<OrganizationActivity>
{
    [Display("Organizations found")]
    public int OrganizationsFound => Items.Count;
}

using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchOrganizationActivityRequest : ActivityRequest
{
    [Display("Hide organizations without eligible users", Description = "Enabled by default. Disable and omit Activity from to include empty organizations.")]
    public bool? HideEmpty { get; set; }
}

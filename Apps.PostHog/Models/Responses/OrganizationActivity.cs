using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class OrganizationActivity : Activity
{
    [Display("Organization ID")]
    public string OrganizationId { get; set; } = "";

    [Display("Eligible users")]
    public long EligibleUsers { get; set; }
}

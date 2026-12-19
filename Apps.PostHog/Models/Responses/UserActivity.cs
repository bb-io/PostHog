using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class UserActivity : Activity
{
    [Display("User ID")]
    public string UserId { get; set; } = "";

    [Display("Email")]
    public string Email { get; set; } = "";

    [Display("Organization IDs")]
    public List<string> OrganizationIds { get; set; } = [];
}

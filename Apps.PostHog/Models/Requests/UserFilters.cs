using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class UserFilters
{
    [Display("Exclude internal and test users", Description = "Apply the PostHog project exclusions. Enabled by default.")]
    public bool? ExcludeInternal { get; set; }

    [Display("Excluded email domains", Description = "Exclude exact email domains such as example.com.")]
    public IEnumerable<string>? Domains { get; set; }
}

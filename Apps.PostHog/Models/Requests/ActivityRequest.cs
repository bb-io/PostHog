using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public abstract class ActivityRequest : SearchRequest
{
    [Display("Activity from", Description = "Include records active on or after this UTC date, keeping lifetime totals.")]
    public DateTime? ActivityFrom { get; set; }
}

using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public abstract class SearchRequest
{
    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }
}

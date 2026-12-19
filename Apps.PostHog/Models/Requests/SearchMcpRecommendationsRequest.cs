using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchMcpRecommendationsRequest : SearchRequest
{
    [Display("Received from", Description = "Include reports received on or after this UTC date.")]
    public DateTime? ReceivedFrom { get; set; }
}

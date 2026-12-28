using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchMcpRecommendationsResponse
{
    [Display("Recommendations")]
    public List<Recommendation> Items { get; set; } = [];

    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }

    [Display("Recommendations found")]
    public int RecommendationsFound => Items.Count;
}

using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchMcpRecommendationsResponse : SearchResult<Recommendation>
{
    [Display("Recommendations found")]
    public int RecommendationsFound => Items.Count;
}

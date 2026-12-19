using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchResult<T>
{
    [Display("Items")]
    public List<T> Items { get; set; } = [];

    [Display("As of")]
    public DateTime AsOf { get; set; }

    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }

    [Display("Returned count")]
    public int ReturnedCount => Items.Count;
}

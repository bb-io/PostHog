using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchUserActivityResponse
{
    [Display("Items")]
    public List<UserActivity> Items { get; set; } = [];

    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }

    [Display("Users found")]
    public int UsersFound => Items.Count;
}

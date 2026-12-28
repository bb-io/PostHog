using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchUserActivityResponse
{
    [Display("Users")]
    public List<UserActivity> Items { get; set; } = [];

    [Display("Continuation token")]
    public string? ContinuationToken { get; set; }

    [Display("Users found")]
    public int UsersFound => Items.Count;

    [Display("User IDs")]
    public List<string> UserIds => Items.Select(u => u.UserId).ToList();
}

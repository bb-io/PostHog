using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class SearchUserActivityResponse : SearchResult<UserActivity>
{
    [Display("Users found")]
    public int UsersFound => Items.Count;
}

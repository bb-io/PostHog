using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class Activity
{
    [Display("MCP tool calls in last 30 days")]
    public long Calls30Days { get; set; }

    [Display("Total MCP tool calls")]
    public long TotalCalls { get; set; }

    [Display("Total product activities")]
    public long TotalActivities { get; set; }

    [Display("Last product activity")]
    public DateTime? LastActivity { get; set; }
}

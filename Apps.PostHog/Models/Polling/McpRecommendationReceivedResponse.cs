using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models.Polling;

public class McpRecommendationReceivedResponse
{
    [Display("Ticket ID", Description = "The PostHog feedback report ID.")]
    public string TicketId { get; set; } = "";

    [Display("User ID")]
    public string UserId { get; set; } = "";

    [Display("Summary")]
    public string Summary { get; set; } = "";
}

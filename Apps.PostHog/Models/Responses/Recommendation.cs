using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models;

public class Recommendation
{
    [Display("Report ID")]
    public string ReportId { get; set; } = "";

    [Display("Event ID")]
    public string EventId { get; set; } = "";

    [Display("User ID")]
    public string UserId { get; set; } = "";

    [Display("Email")]
    public string Email { get; set; } = "";

    [Display("Organization ID")]
    public string OrganizationId { get; set; } = "";

    [Display("Submitted at")]
    public DateTime SubmittedAt { get; set; }

    [Display("Received at")]
    public DateTime ReceivedAt { get; set; }

    [Display("Summary")]
    public string Summary { get; set; } = "";

    [Display("Details")]
    public string Details { get; set; } = "";

    [Display("Friction points")]
    public string FrictionPoints { get; set; } = "";

    [Display("Suggested improvement")]
    public string SuggestedImprovement { get; set; } = "";

    [Display("Category")]
    public string Category { get; set; } = "";

    [Display("Source")]
    public string Source { get; set; } = "";

    [Display("Feedback type")]
    public string FeedbackType { get; set; } = "";

    [Display("Verification")]
    public string Verification { get; set; } = "";

    [Display("Related tools")]
    public List<string> RelatedTools { get; set; } = [];

    [Display("Ticket key")]
    public string TicketKey { get; set; } = "";
}

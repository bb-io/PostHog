using System.Text.Json;
using Apps.PostHog.Models;

namespace Apps.PostHog.Api;

// Column positions follow the SELECT lists in Queries.
internal static class Rows
{
    public static T Feedback<T>(JsonElement row, string project) where T : Recommendation, new()
    {
        var report = row[0].ToString();
        var id = row[1].ToString();
        return new()
        {
            ReportId = report,
            EventId = id,
            ReceivedAt = row[2].GetDateTime(),
            SubmittedAt = row[3].GetDateTime(),
            UserId = row[4].ToString(),
            Email = row[5].ToString(),
            OrganizationId = row[6].ToString(),
            Summary = row[7].ToString(),
            Details = row[8].ToString(),
            FrictionPoints = row[9].ToString(),
            SuggestedImprovement = row[10].ToString(),
            Category = row[11].ToString(),
            Source = row[12].ToString(),
            FeedbackType = row[13].ToString(),
            RelatedTools = Strings(row[14]),
            Verification = row[15].ToString(),
            TicketKey = string.IsNullOrEmpty(report) ? $"posthog/{project}/event/{id}" : $"posthog/{project}/report/{report}"
        };
    }

    private static List<string> Strings(JsonElement value) =>
        string.IsNullOrEmpty(value.ToString()) ? [] : JsonSerializer.Deserialize<List<string>>(value.ToString()) ?? [];

    public static UserActivity User(JsonElement row) => new()
    {
        UserId = row[0].ToString(),
        Email = row[1].ToString(),
        OrganizationIds = Strings(row[2]),
        Calls30Days = row[3].GetInt64(),
        TotalCalls = row[4].GetInt64(),
        TotalActivities = row[5].GetInt64(),
        LastActivity = row[6].Deserialize<DateTime?>()
    };

    public static OrganizationActivity Organization(JsonElement row) => new()
    {
        OrganizationId = row[0].ToString(),
        EligibleUsers = row[1].GetInt64(),
        Calls30Days = row[2].GetInt64(),
        TotalCalls = row[3].GetInt64(),
        TotalActivities = row[4].GetInt64(),
        LastActivity = row[5].Deserialize<DateTime?>()
    };
}

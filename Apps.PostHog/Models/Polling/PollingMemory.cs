namespace Apps.PostHog.Models.Polling;

public class PollingMemory
{
    public DateTime Baseline { get; set; }
    public DateTime CompletedThrough { get; set; }
    public DateTime? PendingUntil { get; set; }
    public DateTime? LastReceived { get; set; }
    public string LastEventId { get; set; } = "";
    public Dictionary<string, DateTime> Recent { get; set; } = new();
}

namespace Apps.PostHog.Models.Polling;

public class PollingMemory
{
    public DateTime? LastPollingTime { get; set; }
    public List<string> Recent { get; set; } = [];
}

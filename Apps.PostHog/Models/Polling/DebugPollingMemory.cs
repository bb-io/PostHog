namespace Apps.PostHog.Models.Polling;

public class DebugPollingMemory
{
    public DateTime? LastPollingTime { get; set; }
    public List<string> Recent { get; set; } = [];
}

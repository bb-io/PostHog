using Blackbird.Applications.Sdk.Common;

namespace Apps.PostHog.Models.Polling;

public class MultipleEventItem
{
    [Display("Item ID")]
    public string Id { get; set; } = "";

    [Display("Text")]
    public string Text { get; set; } = "";

    [Display("Index")]
    public int Index { get; set; }
}

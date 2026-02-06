namespace InteractiveMenu.Models;

public sealed class ReferenceLink
{
    // "character" or "item"
    public string Kind { get; set; } = "character";
    public string TargetId { get; set; } = string.Empty;
}

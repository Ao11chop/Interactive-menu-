using System.Security.Cryptography.Xml;

namespace InteractiveMenu.Models;

public sealed class Note
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<ReferenceLink> References { get; set; } = new();
}

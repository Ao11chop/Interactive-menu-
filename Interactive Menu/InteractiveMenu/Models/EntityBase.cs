namespace InteractiveMenu.Models;

public abstract class EntityBase
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = "/images/placeholder.png";
    public string Description { get; set; } = string.Empty;
}

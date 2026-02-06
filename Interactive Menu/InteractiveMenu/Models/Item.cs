namespace InteractiveMenu.Models;

public sealed class Item : EntityBase
{
    public ItemType Type { get; set; }
    /// <summary>
    /// For weapons: attack bonus. For potions: heal amount.
    /// </summary>
    public int Power { get; set; }
    public int Value { get; set; }
}

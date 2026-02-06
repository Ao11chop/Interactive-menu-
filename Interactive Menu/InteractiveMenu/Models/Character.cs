namespace InteractiveMenu.Models;

public sealed class Character : EntityBase
{
    public CharacterType Type { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
}

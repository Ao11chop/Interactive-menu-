using InteractiveMenu.Models;

namespace InteractiveMenu.Services;

public sealed class GameDataService : IGameDataService
{
    private readonly List<Character> _characters;
    private readonly List<Item> _items;

    public GameDataService()
    {
        // ---- Seed some simple data you can change later ----
        _characters = new()
        {
            new Character
            {
                Id = "pc-hero",
                Name = "Hero",
                Type = CharacterType.Player,
                Health = 100, Attack = 10, Defense = 0,
                ImageUrl = "/images/hero.png",
                Description = "Your player character (HP 100 / ATK 10)."
            },
            new Character
            {
                Id = "mon-cave",
                Name = "Cave Monster",
                Type = CharacterType.Monster,
                Health = 40, Attack = 6, Defense = 0,
                ImageUrl = "/images/monster.png",
                Description = "A basic enemy from your maze."
            }
        };

        _items = new()
        {
            new Item
            {
                Id = "w-sword",
                Name = "Sword",
                Type = ItemType.Weapon,
                Power = 5,
                Value = 25,
                ImageUrl = "/images/sword.png",
                Description = "+5 Attack. Increases the player's AttackPower."
            },
            new Item
            {
                Id = "p-health",
                Name = "Health Potion",
                Type = ItemType.Potion,
                Power = 25,
                Value = 15,
                ImageUrl = "/images/potion.png",
                Description = "Restores 25 HP when used."
            }
        };
    }

    public IReadOnlyList<Character> Characters => _characters;
    public IReadOnlyList<Item> Items => _items;

    public Character? GetCharacter(string id) => _characters.FirstOrDefault(c => c.Id == id);
    public Item? GetItem(string id) => _items.FirstOrDefault(i => i.Id == id);
}

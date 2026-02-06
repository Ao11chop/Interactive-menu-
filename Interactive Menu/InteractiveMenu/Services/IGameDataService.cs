using InteractiveMenu.Models;

namespace InteractiveMenu.Services;

public interface IGameDataService
{
    IReadOnlyList<Character> Characters { get; }
    IReadOnlyList<Item> Items { get; }

    Character? GetCharacter(string id);
    Item? GetItem(string id);
}

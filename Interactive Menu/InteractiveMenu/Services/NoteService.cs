using InteractiveMenu.Models;

namespace InteractiveMenu.Services;

public sealed class NoteService
{
    private readonly INoteStore _store;
    private readonly IGameDataService _data;
    private List<Note> _notes = new();

    public NoteService(INoteStore store, IGameDataService data)
    {
        _store = store;
        _data = data;
    }

    public IReadOnlyList<Note> Notes => _notes;

    public async Task InitializeAsync()
    {
        _notes = await _store.LoadAsync();
    }

    public async Task AddAsync(Note note)
    {
        _notes.Add(note);
        await _store.SaveAsync(_notes);
    }

    public async Task UpdateAsync(Note note)
    {
        var idx = _notes.FindIndex(n => n.Id == note.Id);
        if (idx >= 0) _notes[idx] = note;
        await _store.SaveAsync(_notes);
    }

    public async Task DeleteAsync(string id)
    {
        _notes.RemoveAll(n => n.Id == id);
        await _store.SaveAsync(_notes);
    }

    // For dropdowns in Notes.razor
    public IEnumerable<(string Id, string Name)> AllCharacterOptions() =>
        _data.Characters.Select(c => (c.Id, c.Name));

    public IEnumerable<(string Id, string Name)> AllItemOptions() =>
        _data.Items.Select(i => (i.Id, i.Name));
}

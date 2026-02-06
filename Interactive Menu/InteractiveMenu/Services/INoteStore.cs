using InteractiveMenu.Models;

namespace InteractiveMenu.Services;

public interface INoteStore
{
    Task<List<Note>> LoadAsync();
    Task SaveAsync(List<Note> notes);
}

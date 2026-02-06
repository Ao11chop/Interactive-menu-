using System.Text.Json;
using InteractiveMenu.Models;
using Microsoft.JSInterop;

namespace InteractiveMenu.Services;

public sealed class LocalStorageNoteStore : INoteStore
{
    private const string Key = "interactive-menu-notes";
    private readonly IJSRuntime _js;
    private static readonly JsonSerializerOptions _opts = new(JsonSerializerOptions.Default)
    {
        WriteIndented = false
    };

    public LocalStorageNoteStore(IJSRuntime js) => _js = js;

    public async Task<List<Note>> LoadAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", Key);
        if (string.IsNullOrWhiteSpace(json)) return new();
        return JsonSerializer.Deserialize<List<Note>>(json, _opts) ?? new();
    }

    public async Task SaveAsync(List<Note> notes)
    {
        var json = JsonSerializer.Serialize(notes, _opts);
        await _js.InvokeVoidAsync("localStorage.setItem", Key, json);
    }
}

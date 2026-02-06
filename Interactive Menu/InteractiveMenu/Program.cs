using InteractiveMenu.Components;
using InteractiveMenu.Services;

var builder = WebApplication.CreateBuilder(args);

// .NET 8 Blazor Web App
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register app services
builder.Services.AddSingleton<IGameDataService, GameDataService>();
builder.Services.AddScoped<INoteStore, LocalStorageNoteStore>();
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();

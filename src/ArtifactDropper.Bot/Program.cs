using ArtifactDropper.Bot;
using ArtifactDropper.Bot.Form;
using ArtifactDropper.Bot.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
       .AddEnvironmentVariables()
       .AddUserSecrets<Program>(true);

// Outside of a published build the compressed files of the page lie among those of the build. The host looks there by
// itself in Development only, and `dotnet run` would answer a browser with an empty page.
builder.WebHost.UseStaticWebAssets();

builder.Services
       .AddDropOptions(builder.Configuration)
       .AddDatabase(builder.Configuration)
       .AddTelegram()
       .AddDrops()
       .AddForm();

var app = builder.Build();

await app.InitialiseDatabaseAsync();

app.MapForm();
app.MapStaticAssets();

await app.RunAsync();

using ArtifactDropper.Bot;
using ArtifactDropper.Bot.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
       .AddEnvironmentVariables()
       .AddUserSecrets<Program>(true);

// Hosted services start in the order they are registered, and the check of the channels goes before the receiver on
// purpose: a bot that cannot see who is subscribed stops here, before it takes the first update and leaves somebody
// without the bonus.
builder.Services
       .AddDropOptions(builder.Configuration)
       .AddDatabase(builder.Configuration)
       .AddTelegram()
       .AddDrop();

var host = builder.Build();

await host.InitialiseDatabaseAsync();

await host.RunAsync();

using ArtifactDropper.Bot;
using ArtifactDropper.Bot.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
       .AddEnvironmentVariables()
       .AddUserSecrets<Program>(true);

builder.Services
       .AddDropOptions(builder.Configuration)
       .AddDatabase(builder.Configuration)
       .AddTelegram()
       .AddDrops();

var host = builder.Build();

await host.InitialiseDatabaseAsync();

await host.RunAsync();

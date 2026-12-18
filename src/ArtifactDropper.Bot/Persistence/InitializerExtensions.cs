namespace ArtifactDropper.Bot.Persistence;

internal static class InitializerExtensions
{
    extension(IHost host)
    {
        public async Task InitialiseDatabaseAsync()
        {
            using var scope = host.Services.CreateScope();

            var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();

            await initializer.InitialiseAsync();
        }
    }
}

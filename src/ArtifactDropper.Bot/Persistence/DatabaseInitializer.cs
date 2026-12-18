using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Persistence;

/// <summary>
/// Brings the schema up to the build on every start: the SQLite file is created on the first one, and a release that
/// adds a migration applies it before the first update is handled.
/// </summary>
internal sealed record DatabaseInitializer(DatabaseContext DatabaseContext, ILogger<DatabaseInitializer> Logger)
{
    public async Task InitialiseAsync()
    {
        try
        {
            await DatabaseContext.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "An error occurred while initialising the database");
            throw;
        }
    }
}

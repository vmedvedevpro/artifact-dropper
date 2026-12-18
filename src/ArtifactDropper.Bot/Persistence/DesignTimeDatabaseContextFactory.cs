using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ArtifactDropper.Bot.Persistence;

/// <summary>
/// Used by <c>dotnet ef</c> only. A migration is built from the model, so the address of a live database is not
/// needed; the naming convention is the one of the host, or the migration would name every column differently from what
/// the bot reads.
/// </summary>
internal sealed class DesignTimeDatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    private const string PlaceholderConnectionString = "Host=localhost;Database=artifact_dropper;Username=postgres;Password=postgres";

    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
                      .UseNpgsql(PlaceholderConnectionString)
                      .UseSnakeCaseNamingConvention()
                      .Options;

        return new DatabaseContext(options);
    }
}

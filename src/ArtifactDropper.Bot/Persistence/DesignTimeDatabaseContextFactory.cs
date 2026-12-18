using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ArtifactDropper.Bot.Persistence;

/// <summary>
/// Used by <c>dotnet ef</c> only. A migration is built from the model, so no database is opened; the naming convention
/// is the one of the host, or the migration would name every column differently from what the bot reads.
/// </summary>
internal sealed class DesignTimeDatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    private const string PlaceholderConnectionString = "Data Source=design-time.db";

    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
                      .UseSqlite(PlaceholderConnectionString)
                      .UseSnakeCaseNamingConvention()
                      .Options;

        return new DatabaseContext(options);
    }
}

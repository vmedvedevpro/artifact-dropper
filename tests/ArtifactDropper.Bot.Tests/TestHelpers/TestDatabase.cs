using ArtifactDropper.Bot.Persistence;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>
/// A SQLite database in memory, brought up by the migrations of the bot: the provider, the naming and the schema are the
/// ones of a deployment, and a model changed without a migration fails here before it fails on a server. The database
/// lives as long as the connection, so a test reads what a handler wrote through a context of its own.
/// </summary>
internal sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    private TestDatabase()
    {
    }

    public static async Task<TestDatabase> CreateAsync()
    {
        var database = new TestDatabase();

        await database._connection.OpenAsync();
        await using var context = database.NewContext();
        await context.Database.MigrateAsync();

        return database;
    }

    public DatabaseContext NewContext() =>
        new(new DbContextOptionsBuilder<DatabaseContext>().UseSqlite(_connection).UseSnakeCaseNamingConvention().Options);

    public async ValueTask DisposeAsync() => await _connection.DisposeAsync();
}

using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Tests.TestHelpers;

/// <summary>
/// A database of one test, in memory. Each context is new, the way each update of the host gets its own, so what a
/// test reads back is what was saved and not what one context still tracks.
/// </summary>
internal sealed class TestDatabase
{
    private readonly string _name = Guid.NewGuid().ToString();

    public void Configure(DbContextOptionsBuilder builder) => builder.UseInMemoryDatabase(_name);

    public DatabaseContext NewContext()
    {
        var builder = new DbContextOptionsBuilder<DatabaseContext>();
        Configure(builder);

        return new DatabaseContext(builder.Options);
    }

    public async Task<Drop> AddAsync(Drop drop)
    {
        await using var context = NewContext();
        context.Drops.Add(drop);
        await context.SaveChangesAsync();

        return drop;
    }

    /// <summary>Every drop, the deleted ones included.</summary>
    public async Task<List<Drop>> DropsAsync()
    {
        await using var context = NewContext();

        return await context.Drops.IgnoreQueryFilters().ToListAsync();
    }
}

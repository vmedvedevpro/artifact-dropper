using ArtifactDropper.Bot.Persistence;

using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Tests.Persistence;

public class MigrationsTests
{
    /// <summary>
    /// A change of the model without its migration passes every other test, which run on a database in memory, and
    /// fails on the first update in production with a column that is not there.
    /// </summary>
    [Fact]
    public void Model_ShouldHaveNoChangesOutsideTheMigrations()
    {
        using var context = new DesignTimeDatabaseContextFactory().CreateDbContext([]);

        context.Database.HasPendingModelChanges().Should().BeFalse();
    }
}

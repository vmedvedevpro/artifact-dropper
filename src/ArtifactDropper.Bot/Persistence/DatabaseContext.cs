using ArtifactDropper.Bot.Leads;

using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Persistence;

internal sealed class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Lead> Leads => Set<Lead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
}

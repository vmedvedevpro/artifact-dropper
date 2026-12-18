using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Leads;
using ArtifactDropper.Bot.Users;

using Microsoft.EntityFrameworkCore;

namespace ArtifactDropper.Bot.Persistence;

internal sealed class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<UserProfile> Users => Set<UserProfile>();

    public DbSet<Drop> Drops => Set<Drop>();

    public DbSet<Lead> Leads => Set<Lead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
}

using ArtifactDropper.Bot.Leads;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtifactDropper.Bot.Persistence.Configuration;

internal sealed class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.HasKey(l => l.Id);

        // The key is the Telegram user id, never a number the database counts.
        builder.Property(l => l.Id).ValueGeneratedNever();
    }
}

using ArtifactDropper.Bot.Leads;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtifactDropper.Bot.Persistence.Configuration;

internal sealed class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.HasKey(l => new { l.UserId, l.DropCode });

        builder.Property(l => l.DropCode).HasMaxLength(DropConfiguration.CodeMaxLength);

        // The leads of a drop, which is how its admin's channel is counted.
        builder.HasIndex(l => l.DropCode);
    }
}

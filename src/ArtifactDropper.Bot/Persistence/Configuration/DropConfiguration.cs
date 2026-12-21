using ArtifactDropper.Bot.Drops;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtifactDropper.Bot.Persistence.Configuration;

internal sealed class DropConfiguration : IEntityTypeConfiguration<Drop>
{
    /// <summary>The longest parameter a <c>t.me/&lt;bot&gt;?start=</c> link carries.</summary>
    public const int CodeMaxLength = 64;

    private const int TextKindMaxLength = 32;

    private const string DropCode = nameof(DropCode);

    public void Configure(EntityTypeBuilder<Drop> builder)
    {
        builder.HasKey(d => d.Code);

        builder.Property(d => d.Code).HasMaxLength(CodeMaxLength);

        // A deleted drop is kept for the analytics, and the bot never sees it again.
        builder.HasQueryFilter(d => d.DeletedAt == null);

        // Owned, so a drop is always read together with its texts. A kind goes by its name: a number would tie the rows to
        // the order of the enum.
        builder.OwnsMany(
            d => d.Texts,
            texts =>
            {
                texts.ToTable("drop_texts");
                texts.WithOwner().HasForeignKey(DropCode);
                texts.HasKey(DropCode, nameof(DropText.Kind));
                texts.Property(t => t.Kind).HasConversion<string>().HasMaxLength(TextKindMaxLength);
            });

        // The drops of an admin for /list, and the drops of a channel for whoever picks it.
        builder.HasIndex(d => d.AddedBy);
        builder.HasIndex(d => d.ChannelId);
    }
}

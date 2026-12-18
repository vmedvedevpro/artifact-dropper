using ArtifactDropper.Bot.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtifactDropper.Bot.Persistence.Configuration;

internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasKey(u => u.Id);

        // The key is the Telegram user id, never a number the database counts.
        builder.Property(u => u.Id).ValueGeneratedNever();
    }
}

using ArtifactDropper.Bot.Persistence;

using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Users;

internal static class UserRegistration
{
    extension(DatabaseContext database)
    {
        /// <summary>
        /// The profile of the user, stored before the update is handled: somebody whose welcome failed on the way is in
        /// the base all the same. A new profile takes the time of this visit; a known one gets the names refreshed.
        /// </summary>
        public async Task RememberUserAsync(User user, DateTimeOffset now, CancellationToken cancellationToken)
        {
            var profile = await database.Users.FindAsync([user.Id], cancellationToken);

            if (profile is null)
            {
                profile = new UserProfile { Id = user.Id, FirstSeenAt = now };
                database.Users.Add(profile);
            }

            profile.Username = user.Username;
            profile.FirstName = user.FirstName;
            profile.LastName = user.LastName;
            profile.LastSeenAt = now;

            await database.SaveChangesAsync(cancellationToken);
        }
    }
}

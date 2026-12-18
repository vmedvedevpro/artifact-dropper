using ArtifactDropper.Bot.Persistence;

using Telegram.Bot.Types;

namespace ArtifactDropper.Bot.Leads;

internal static class LeadRegistration
{
    extension(DatabaseContext database)
    {
        /// <summary>
        /// The lead of the user, stored before anything is sent to them: a person whose welcome failed on the way is in
        /// the base all the same. A new lead takes the source and the time of this visit; a known one only gets the
        /// name and the username refreshed.
        /// </summary>
        public async Task<Lead> RememberAsync(User user, string? source, DateTimeOffset now, CancellationToken cancellationToken)
        {
            var lead = await database.Leads.FindAsync([user.Id], cancellationToken);

            if (lead is null)
            {
                lead = new Lead { Id = user.Id, Source = source, StartedAt = now };
                database.Leads.Add(lead);
            }

            lead.Username = user.Username;
            lead.FirstName = user.FirstName;

            await database.SaveChangesAsync(cancellationToken);

            return lead;
        }
    }
}

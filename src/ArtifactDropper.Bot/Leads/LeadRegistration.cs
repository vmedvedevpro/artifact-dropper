using ArtifactDropper.Bot.Persistence;

namespace ArtifactDropper.Bot.Leads;

internal static class LeadRegistration
{
    extension(DatabaseContext database)
    {
        /// <summary>The lead of the user in the drop, stored the first time the user opens it.</summary>
        public async Task<Lead> RememberLeadAsync(long userId, string dropCode, DateTimeOffset now, CancellationToken cancellationToken)
        {
            if (await database.Leads.FindAsync([userId, dropCode], cancellationToken) is { } lead)
                return lead;

            lead = new Lead { UserId = userId, DropCode = dropCode, StartedAt = now };
            database.Leads.Add(lead);

            await database.SaveChangesAsync(cancellationToken);

            return lead;
        }
    }
}

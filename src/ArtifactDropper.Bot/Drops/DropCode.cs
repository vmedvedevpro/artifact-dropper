using System.Security.Cryptography;

namespace ArtifactDropper.Bot.Drops;

/// <summary>
/// The code of a new drop. Random rather than counted, so that the drops of other admins cannot be walked through one
/// by one; letters and digits that are not mistaken for one another, the way a link is read off a screen.
/// </summary>
internal static class DropCode
{
    private const string Alphabet = "abcdefghijkmnpqrstuvwxyz23456789";

    private const int Length = 8;

    public static string New() => RandomNumberGenerator.GetString(Alphabet, Length);
}

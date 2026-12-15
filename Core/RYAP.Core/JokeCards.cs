using System.Globalization;

namespace RYAP.Core;

/// <summary>
/// Where a joke's own page and its link-preview picture (Open Graph) live. The picture's address
/// carries a version made from the setup, so a fixed typo gets a fresh picture past any cache.
/// </summary>
public static class JokeCards
{
    public const int Width = 1200;
    public const int Height = 630;

    /// <summary>The site's own picture, for links to the home page and its sheets.</summary>
    public const string SitePicture = "og/site.jpg";

    /// <summary>The setup on the site's own picture: the joke that started it all.</summary>
    public const string SiteQuestion = "How does a pirate go on vacation?";

    public static string Page(int jokeId) => string.Create(CultureInfo.InvariantCulture, $"jokes/{jokeId}");

    public static string Picture(int jokeId, string question) =>
        string.Create(CultureInfo.InvariantCulture, $"og/jokes/{jokeId}.jpg?v={Version(question)}");

    /// <summary>A short, stable fingerprint of the setup (32-bit FNV-1a, in hex): the same everywhere, every run.</summary>
    public static string Version(string question)
    {
        ArgumentNullException.ThrowIfNull(question);

        var hash = 2166136261u;

        foreach (var c in question)
        {
            hash ^= c;
            hash *= 16777619u;
        }

        return hash.ToString("x8", CultureInfo.InvariantCulture);
    }
}

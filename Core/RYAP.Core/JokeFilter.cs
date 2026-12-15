namespace RYAP.Core;

/// <summary>
/// Narrows a list of jokes. Every part left unset lets every joke through, and the parts
/// combine: a joke must pass them all.
/// <list type="bullet">
/// <item><see cref="Words"/>: each word must turn up in the question, the answer, or the
/// teller's name or home. Case doesn't matter, and a hyphen matches the dashes the jokes use
/// ("R-V" finds "R–V").</item>
/// <item><see cref="Stars"/>: rated jokes whose average rounds to exactly this many stars
/// (0 is the skull). See <see cref="RatingRules.Band"/>.</item>
/// <item><see cref="Unrated"/>: only jokes nobody has rated yet.</item>
/// <item><see cref="Year"/>: jokes added that year.</item>
/// <item><see cref="Tellers"/>: jokes told by any of these tellers (by name, ignoring case).</item>
/// </list>
/// </summary>
public sealed record JokeFilter
{
    private static readonly char[] Dashes = ['‐', '‑', '‒', '–', '—', '−'];

    public string? Words { get; init; }

    public int? Stars { get; init; }

    public bool Unrated { get; init; }

    public int? Year { get; init; }

    public IReadOnlyCollection<string> Tellers { get; init; } = [];

    public bool IsEmpty =>
        string.IsNullOrWhiteSpace(Words) && Stars is null && !Unrated && Year is null && Tellers.Count == 0;

    public bool Matches(Joke joke)
    {
        ArgumentNullException.ThrowIfNull(joke);

        return Matches(joke.Rating, joke.AddedOn, joke.AuthorName,
            joke.Question, joke.Answer, joke.AuthorName, joke.AuthorLocation);
    }

    /// <summary>The same test for a joke in the crew's quarters, whatever its status.</summary>
    public bool Matches(ModeratedJoke joke)
    {
        ArgumentNullException.ThrowIfNull(joke);

        return Matches(joke.Rating, joke.AddedOn, joke.AuthorName,
            joke.Question, joke.Answer, joke.AuthorName, joke.AuthorLocation);
    }

    private bool Matches(JokeRating rating, DateOnly addedOn, string teller, params ReadOnlySpan<string> fields)
    {
        if (Unrated && rating.Count > 0)
            return false;

        if (Stars is { } stars && (rating.Count == 0 || RatingRules.Band(rating.Average) != stars))
            return false;

        if (Year is { } year && addedOn.Year != year)
            return false;

        if (Tellers.Count > 0 && !Tellers.Contains(teller.Trim(), StringComparer.OrdinalIgnoreCase))
            return false;

        if (string.IsNullOrWhiteSpace(Words))
            return true;

        foreach (var word in Normalize(Words).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var found = false;

            foreach (var field in fields)
                found |= Holds(field, word);

            if (!found)
                return false;
        }

        return true;
    }

    private static bool Holds(string text, string word) =>
        Normalize(text).Contains(word, StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string text)
    {
        foreach (var dash in Dashes)
            text = text.Replace(dash, '-');

        return text;
    }
}

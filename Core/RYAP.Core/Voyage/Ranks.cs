namespace RYAP.Core.Voyage;

/// <summary>A rank aboard, earned at <see cref="Doubloons"/>.</summary>
public sealed record Rank(string Name, int Doubloons);

/// <summary>
/// Doubloons and the ranks they buy. A visitor earns <see cref="PerJokeSeen"/> for each joke they're
/// shown, <see cref="PerJokeRated"/> for each they rate, and <see cref="PerEgg"/> for each easter egg.
/// Every rank reveals another clue to an egg not yet found.
/// </summary>
public static class Ranks
{
    public const int PerJokeSeen = 1;
    public const int PerJokeRated = 2;
    public const int PerEgg = 10;

    /// <summary>Clues shown before the first promotion.</summary>
    public const int FirstClues = 2;

    public static IReadOnlyList<Rank> All { get; } =
    [
        new("Landlubber", 0),
        new("Stowaway", 5),
        new("Deckhand", 15),
        new("Powder monkey", 30),
        new("Swabbie", 50),
        new("Gunner", 80),
        new("Bosun", 120),
        new("Quartermaster", 170),
        new("First mate", 230),
        new("Captain", 300),
        new("Pirate legend", 400)
    ];

    public static int Doubloons(int seen, int rated, int eggs) =>
        Math.Max(0, seen) * PerJokeSeen + Math.Max(0, rated) * PerJokeRated + Math.Max(0, eggs) * PerEgg;

    public static Rank Of(int doubloons) => All.Last(r => r.Doubloons <= doubloons);

    /// <summary>The rank after this many doubloons, or null at the top.</summary>
    public static Rank? Next(int doubloons) => All.FirstOrDefault(r => r.Doubloons > doubloons);

    /// <summary>How many clues this many doubloons reveals: two to start, one more per rank.</summary>
    public static int Clues(int doubloons) => FirstClues + IndexOf(Of(doubloons));

    private static int IndexOf(Rank rank) => All.ToList().IndexOf(rank);
}

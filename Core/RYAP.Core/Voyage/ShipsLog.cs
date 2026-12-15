namespace RYAP.Core.Voyage;

/// <summary>Something worth a cheer: an egg found, or a promotion (or both at once).</summary>
public sealed record LogNews(Egg? Egg, Rank? Promotion);

/// <summary>
/// One visitor's captain's log: the jokes they've been shown, how many they've rated, and the
/// eggs they've found (with the day). It lives in their own browser; the site never sees it.
/// </summary>
public sealed class ShipsLog
{
    private readonly HashSet<int> seen = [];
    private readonly Dictionary<string, DateOnly> eggs = new(StringComparer.Ordinal);
    private readonly HashSet<string> papers = new(StringComparer.Ordinal);

    /// <summary>The ship's articles: read all three for <see cref="Eggs.SeaLawyer"/>.</summary>
    public static IReadOnlyList<string> Articles { get; } = ["terms", "privacy", "cookies"];

    public IReadOnlyCollection<int> Seen => seen;

    public IReadOnlyDictionary<string, DateOnly> Found => eggs;

    public IReadOnlyCollection<string> Papers => papers;

    /// <summary>How many jokes this browser has rated (the site keeps those; this only counts them).</summary>
    public int Rated { get; private set; }

    /// <summary>How many approved jokes there are, for <see cref="Eggs.SevenSeas"/>.</summary>
    public int JokeCount { get; set; }

    public int Doubloons => Ranks.Doubloons(seen.Count, Rated, eggs.Count);

    public Rank Rank => Ranks.Of(Doubloons);

    /// <summary>The eggs not yet found whose clues this rank reveals, in order.</summary>
    public IEnumerable<Egg> Clues => Eggs.All.Where(e => !eggs.ContainsKey(e.Id)).Take(Ranks.Clues(Doubloons));

    /// <summary>Puts back a log saved earlier, without any cheering.</summary>
    public void Restore(IEnumerable<int> seenIds, IReadOnlyDictionary<string, DateOnly> found, IEnumerable<string> read)
    {
        ArgumentNullException.ThrowIfNull(seenIds);
        ArgumentNullException.ThrowIfNull(found);
        ArgumentNullException.ThrowIfNull(read);

        seen.UnionWith(seenIds);

        foreach (var (id, day) in found)
        {
            if (Eggs.Find(id) is not null)
                eggs.TryAdd(id, day);
        }

        papers.UnionWith(read.Where(Articles.Contains));
    }

    public LogNews? Saw(int jokeId, DateOnly today) => Change(() =>
    {
        seen.Add(jokeId);
        return JokeCount > 0 && seen.Count >= JokeCount ? Eggs.SevenSeas : null;
    }, today);

    /// <summary>The visitor's ratings now number <paramref name="count"/>; their latest gave <paramref name="stars"/>.</summary>
    public LogNews? RatedJokes(int count, int? stars, DateOnly today) => Change(() =>
    {
        Rated = Math.Max(0, count);

        if (stars == RatingRules.MinStars)
            return Eggs.Plank;

        return Rated >= Eggs.CriticRatings ? Eggs.Critic : null;
    }, today);

    /// <summary>The visitor has read one of the site's sheets ("terms", "privacy" and so on).</summary>
    public LogNews? Read(string sheet, DateOnly today) => Change(() =>
    {
        if (Articles.Contains(sheet))
            papers.Add(sheet);

        return Articles.All(papers.Contains) ? Eggs.SeaLawyer : null;
    }, today);

    public LogNews? Find(string eggId, DateOnly today) => Change(() => eggId, today);

    /// <summary>The hunt in the list of jokes, for the eggs hidden in words.</summary>
    public LogNews? Hunted(string words, DateOnly today) => Change(() =>
    {
        var hunt = (words ?? "").Trim();

        if (hunt.Equals("parker", StringComparison.OrdinalIgnoreCase))
            return Eggs.Parker;

        return Eggs.TreasureWords.Any(w => hunt.Equals(w, StringComparison.OrdinalIgnoreCase)) ? Eggs.Treasure : null;
    }, today);

    /// <summary>The eggs that hang on the day and the hour the visitor comes aboard.</summary>
    public LogNews? Arrived(DateTime localNow) => Change(() => localNow switch
    {
        { Month: 9, Day: 19 } => Eggs.PirateDay,
        { Hour: < 4 } => Eggs.NightWatch,
        _ => null
    }, DateOnly.FromDateTime(localNow));

    // Makes a change, finds the egg it earned (if new), and says what's worth a cheer.
    private LogNews? Change(Func<string?> change, DateOnly today)
    {
        var before = Rank;
        var eggId = change();
        var egg = eggId is not null && Eggs.Find(eggId) is { } found && eggs.TryAdd(found.Id, today) ? found : null;
        var after = Rank;

        return egg is null && after == before ? null : new LogNews(egg, after == before ? null : after);
    }
}

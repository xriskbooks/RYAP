// Writes Core/RYAP.Data/Scripts/0007_SeedSimulatedRatings.sql: made-up 1-to-5 ratings for every
// joke in the seed scripts, from a crowd of simulated voters with different tastes, so the site
// doesn't open with every joke unrated. Fixed seed: the same script every run.
//
//   dotnet run tools/seed-ratings.cs -- Core/RYAP.Data/Scripts
//
// Each joke gets a hidden "hilarity" (a few rules of thumb about what makes these jokes land,
// plus luck). Each simulated voter belongs to one crowd, and each crowd turns hilarity into stars
// its own way. Their voter ids start "sim-", so the ratings can be told apart (and removed) later:
//   DELETE FROM Ratings WHERE VoterId LIKE 'sim-%';

#:property ManagePackageVersionsCentrally=false
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

var scripts = args.Length > 0 ? args[0] : "Core/RYAP.Data/Scripts";
var random = new Random(919); // Talk Like a Pirate Day, 19 September.

const int VoterPool = 499; // Prime, so stepping through it by 7 never repeats a voter for one joke.
const int VoterStep = 7;

var jokes = ReadJokes(scripts).ToList();
var crowds = Crowd.All;

// Every simulated voter is in one crowd for good: the same people, the same tastes, on every joke.
var voterCrowd = Enumerable.Range(0, VoterPool).Select(_ => Pick(crowds, c => c.Share, random)).ToArray();

var lines = new List<string>();
var totals = new int[6];

foreach (var joke in jokes)
{
    var hilarity = Hilarity(joke);
    var votes = Votes(joke);
    var first = random.Next(VoterPool);
    var stars = new StringBuilder(votes);

    for (var i = 0; i < votes; i++)
    {
        var crowd = voterCrowd[(first + i * VoterStep) % VoterPool];
        var rating = crowd.Rate(joke, hilarity, random);
        stars.Append(rating);
        totals[rating]++;
    }

    lines.Add($"    ('{Sql(joke.Question)}', {first}, '{stars}')");
}

var path = Path.Combine(scripts, "0007_SeedSimulatedRatings.sql");
File.WriteAllText(path, Script(lines), new UTF8Encoding(false));

Console.WriteLine($"{jokes.Count} jokes, {totals.Sum()} ratings: " +
    string.Join(", ", Enumerable.Range(1, 5).Select(s => $"{s}★ {totals[s]}")) + $" -> {path}");

// Rules of thumb for these jokes, as a z-score: a short zinger lands harder; the "R–" pun is the
// house style; a joke that leans on the one before it ("What was his second major?") falls flat
// alone; a long, wordy setup drags. Then luck, which counts for most of it.
double Hilarity(Joke joke)
{
    var score = 0.0;

    if (joke.Answer.Length <= 22) score += 0.35;
    if (joke.Answer.Length > 50) score -= 0.3;
    if (joke.Answer.Contains("R–", StringComparison.Ordinal)) score += 0.2;
    if (joke.Question.Length > 70) score -= 0.25;
    if (Regex.IsMatch(joke.Question, @"^(What was his|After the|Why did the pirate want to go to R–)")) score -= 0.6;

    return score + Normal(random) * 0.85;
}

// Older jokes have been on the site longer, so more people have rated them; a few are favourites.
int Votes(Joke joke)
{
    var (median, spread) = joke.AddedOn.Year < 2010 ? (22.0, 0.55) : (9.0, 0.6);
    var votes = (int)Math.Round(median * Math.Exp(Normal(random) * spread));

    return Math.Clamp(votes, 3, 90);
}

static T Pick<T>(IReadOnlyList<T> items, Func<T, double> weight, Random random)
{
    var roll = random.NextDouble() * items.Sum(weight);

    foreach (var item in items)
    {
        roll -= weight(item);

        if (roll <= 0)
            return item;
    }

    return items[^1];
}

static double Normal(Random random)
{
    // Box-Muller.
    var u = 1.0 - random.NextDouble();
    var v = random.NextDouble();

    return Math.Sqrt(-2.0 * Math.Log(u)) * Math.Cos(2.0 * Math.PI * v);
}

static string Sql(string text) => text.Replace("'", "''", StringComparison.Ordinal);

static IEnumerable<Joke> ReadJokes(string scripts)
{
    // 0002: (Id, AuthorId, 'Question', 'Answer', 'yyyy-MM-dd', ...)
    var old = File.ReadAllText(Path.Combine(scripts, "0002_SeedJokes.sql"));

    foreach (Match m in Regex.Matches(old, @"\(\d+, \d+, '((?:[^']|'')*)', '((?:[^']|'')*)', '(\d{4}-\d\d-\d\d)'"))
        yield return new Joke(Unquote(m.Groups[1].Value), Unquote(m.Groups[2].Value),
            DateOnly.ParseExact(m.Groups[3].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture));

    // 0004: ('Question', 'Answer'), all added 2026-12-09.
    var added = File.ReadAllText(Path.Combine(scripts, "0004_AddPirateJokes.sql"));

    foreach (Match m in Regex.Matches(added, @"^\s*\('((?:[^']|'')*)', '((?:[^']|'')*)'\)", RegexOptions.Multiline))
        yield return new Joke(Unquote(m.Groups[1].Value), Unquote(m.Groups[2].Value), new DateOnly(2026, 12, 9));
}

static string Unquote(string text) => text.Replace("''", "'", StringComparison.Ordinal);

static string Script(List<string> lines) => $"""
    -- Simulated ratings, so the site doesn't open with every joke unrated. Written by
    -- tools/seed-ratings.cs (run it again to change them; it always writes the same thing).
    --
    -- A crowd of 499 made-up voters, "sim-000" to "sim-498", each with a taste of their own:
    -- generous chucklers, pun purists, groaners, kids, old salts, contrarians and drive-by
    -- voters who only give 1s and 5s. Every joke has a hidden hilarity, and each voter turns it
    -- into 1 to 5 stars their own way, so the averages spread out like real ones.
    --
    -- Each row is a joke's setup, the first voter, and one digit per vote: voter i of a joke
    -- is (first + 7 i) mod 499. Rated at made-up times over 10 to 14 December 2026.
    -- Real voters' ids are 32 hex digits, so none can clash. To take every simulated vote away:
    --   DELETE FROM Ratings WHERE VoterId LIKE 'sim-%';
    --
    -- The second statement gives any other approved joke still without a rating (one a visitor
    -- sent in) a handful of middling votes, at random.

    WITH RECURSIVE
    seed (Question, FirstVoter, Stars) AS (VALUES
    {string.Join(",\n", lines)}
    ),
    vote (Question, FirstVoter, Stars, I) AS (
        SELECT Question, FirstVoter, Stars, 0 FROM seed
        UNION ALL
        SELECT Question, FirstVoter, Stars, I + 1 FROM vote WHERE I + 1 < length(Stars)
    )
    INSERT INTO Ratings (JokeId, VoterId, NetworkId, Stars, RatedOnUtc)
    SELECT j.Id,
           printf('sim-%03d', (v.FirstVoter + v.I * {VoterStep}) % {VoterPool}),
           NULL,
           CAST(substr(v.Stars, v.I + 1, 1) AS INTEGER),
           strftime('%Y-%m-%dT%H:%M:%SZ', '2026-12-10', '+' || ((v.FirstVoter * 7919 + v.I * 104729) % 432000) || ' seconds')
    FROM vote v
    JOIN Jokes j ON j.Question = v.Question AND j.Status = 2
    WHERE true
    ON CONFLICT (JokeId, VoterId) DO NOTHING;

    WITH RECURSIVE
    n (I) AS (SELECT 0 UNION ALL SELECT I + 1 FROM n WHERE I < 11),
    unrated (Id) AS MATERIALIZED (
        SELECT j.Id FROM Jokes j
        WHERE j.Status = 2 AND NOT EXISTS (SELECT 1 FROM Ratings r WHERE r.JokeId = j.Id)
    )
    INSERT INTO Ratings (JokeId, VoterId, NetworkId, Stars, RatedOnUtc)
    SELECT u.Id,
           printf('sim-%03d', (u.Id * 13 + n.I * {VoterStep}) % {VoterPool}),
           NULL,
           CASE abs(random()) % 10 WHEN 0 THEN 1 WHEN 1 THEN 2 WHEN 2 THEN 2 WHEN 3 THEN 3 WHEN 4 THEN 3
                                   WHEN 5 THEN 3 WHEN 6 THEN 4 WHEN 7 THEN 4 WHEN 8 THEN 4 ELSE 5 END,
           strftime('%Y-%m-%dT%H:%M:%SZ', '2026-12-10', '+' || ((u.Id * 7919 + n.I * 104729) % 432000) || ' seconds')
    FROM unrated u
    JOIN n ON n.I < 4 + (u.Id % 6)
    WHERE true
    ON CONFLICT (JokeId, VoterId) DO NOTHING;

    """;

internal sealed record Joke(string Question, string Answer, DateOnly AddedOn);

/// <summary>
/// A kind of voter. <see cref="Mean"/> turns a joke's hilarity (a z-score) into the stars this
/// crowd would give on average; <see cref="Spread"/> is how much one voter wobbles round that.
/// </summary>
internal sealed record Crowd(string Name, double Share, Func<Joke, double, double> Mean, double Spread, Func<Random, int?>? Override = null)
{
    private static readonly string[] SeaWords =
        ["ship", "sea", "sail", "parrot", "plank", "treasure", "anchor", "captain", "boat", "island", "gold", "crew", "hook"];

    public static IReadOnlyList<Crowd> All { get; } =
    [
        // Laughs at nearly anything; a groaner still gets a 3.
        new("chuckler", 0.28, (_, h) => 3.7 + 0.55 * h, 0.75),
        // Rewards a clever pun and punishes a lazy one.
        new("pun purist", 0.14, (_, h) => 3.0 + 1.3 * h, 0.55),
        // Groans at puns on principle; only the best win them over.
        new("groaner", 0.14, (_, h) => 2.2 + 0.8 * h, 0.85),
        // A six-year-old: loves it short and silly.
        new("kid", 0.10, (j, h) => 4.2 + 0.3 * h + (j.Answer.Length <= 18 ? 0.4 : -0.2), 0.7),
        // Wants proper pirate business: ships, parrots, planks.
        new("old salt", 0.10, (j, h) => 3.1 + 0.8 * h + (SeaWords.Any(w => (j.Question + " " + j.Answer).Contains(w, StringComparison.OrdinalIgnoreCase)) ? 0.5 : 0), 0.7),
        // Likes what others don't.
        new("contrarian", 0.05, (_, h) => 3.0 - 0.7 * h, 1.1),
        // Clicks once and leaves: a 5 if it got a smile, a 1 if not, now and then something between.
        new("drive-by", 0.19, (_, h) => 3.0 + h, 1.0, r => r.NextDouble() switch { < 0.15 => 3, < 0.25 => 4, _ => null }),
    ];

    public int Rate(Joke joke, double hilarity, Random random)
    {
        if (Override?.Invoke(random) is { } fixedStars)
            return fixedStars;

        var u = 1.0 - random.NextDouble();
        var v = random.NextDouble();
        var noise = Math.Sqrt(-2.0 * Math.Log(u)) * Math.Cos(2.0 * Math.PI * v);
        var stars = Mean(joke, hilarity) + noise * Spread;

        // Drive-by voters only use the ends of the scale.
        if (Name == "drive-by")
            return stars >= 3.0 ? 5 : 1;

        return Math.Clamp((int)Math.Round(stars, MidpointRounding.AwayFromZero), 1, 5);
    }
}

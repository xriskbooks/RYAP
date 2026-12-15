namespace RYAP.Core.Voyage;

/// <summary>What the ship does when an egg is found.</summary>
public enum EggEffect
{
    None,
    Rock,
    Shake,
    Coins,
    Kraken,
    Parrot,
    Flag
}

/// <summary>
/// A hidden thing to find on the site. <see cref="Clue"/> shows in the captain's log once the
/// finder's rank reveals it; <see cref="Found"/> is the cheer when they find it.
/// </summary>
public sealed record Egg(string Id, string Name, string Clue, string Found, EggEffect Effect);

/// <summary>Every easter egg aboard, in the order their clues are revealed.</summary>
public static class Eggs
{
    public const string Arrr = "arrr";
    public const string Kraken = "kraken";
    public const string Colours = "colours";
    public const string Broadside = "broadside";
    public const string Circumnavigator = "circumnavigator";
    public const string Plank = "plank";
    public const string Critic = "critic";
    public const string Parker = "parker";
    public const string Treasure = "treasure";
    public const string NightWatch = "night-watch";
    public const string PirateDay = "pirate-day";
    public const string Signature = "signature";
    public const string Polly = "polly";
    public const string LidFlapper = "lid-flapper";
    public const string SeaLawyer = "sea-lawyer";
    public const string Helmsman = "helmsman";
    public const string SevenSeas = "seven-seas";
    public const string Messenger = "messenger";

    /// <summary>Jokes to rate for <see cref="Critic"/>.</summary>
    public const int CriticRatings = 10;

    /// <summary>Shots, inside <see cref="BroadsideWindow"/>, for <see cref="Broadside"/>.</summary>
    public const int BroadsideShots = 8;

    public static readonly TimeSpan BroadsideWindow = TimeSpan.FromSeconds(4);

    /// <summary>Opens and shuts of the chest on one joke for <see cref="LidFlapper"/>.</summary>
    public const int LidFlaps = 6;

    /// <summary>Clicks on the flag for <see cref="Colours"/>.</summary>
    public const int FlagPokes = 5;

    /// <summary>Clicks on the ship for <see cref="Polly"/>.</summary>
    public const int ShipTaps = 3;

    /// <summary>Jokes steered through with the arrow keys for <see cref="Helmsman"/>.</summary>
    public const int HelmTurns = 15;

    /// <summary>Words that, typed into the list's hunt, find <see cref="Treasure"/>.</summary>
    public static IReadOnlyList<string> TreasureWords { get; } = ["treasure", "doubloon", "x marks the spot"];

    public static IReadOnlyList<Egg> All { get; } =
    [
        new(Arrr, "Arrr-ticulate", "A pirate's favourite word works on yer keyboard too. Type it (with plenty of r's) anywhere on the ship.",
            "Arrr! The whole ship rocks with ye.", EggEffect.Rock),
        new(Critic, "Ship's critic", $"Rate {CriticRatings} jokes. Any rating counts, even the skull.",
            "Ten jokes judged. The crew respects a sharp eye.", EggEffect.Coins),
        new(Plank, "Walk the plank", "Some jokes deserve the skull. Give one.",
            "Off the plank it goes! Splash.", EggEffect.Rock),
        new(Circumnavigator, "Circumnavigator", "Sail past the last joke, and ye'll find yerself back where ye started.",
            "Round the world and back to port!", EggEffect.Coins),
        new(Broadside, "Broadside!", $"Fire the cannons like ye mean it: {BroadsideShots} shots, quick as ye can.",
            "BOOM! A full broadside. The ship shudders.", EggEffect.Shake),
        new(Colours, "Show yer colours", "The flag at the masthead likes a poke. Keep pokin'.",
            "The Jolly Roger spins in the wind!", EggEffect.Flag),
        new(Polly, "Pretty Polly", "Tap the ship a few times and see who flies by.",
            "Squawk! Pieces of eight! Pieces of eight!", EggEffect.Parrot),
        new(LidFlapper, "Lid flapper", "Open and shut the treasure chest over and over on one joke.",
            "Stop flappin' that lid, ye'll scare off the gold! Oh, too late.", EggEffect.Coins),
        new(Treasure, "X marks the spot", "Hunt the list of jokes fer what every pirate be after.",
            "Ye dug in the right spot. Doubloons!", EggEffect.Coins),
        new(Parker, "The lad who started it all", "Hunt the list fer the nephew who told the very first joke.",
            "Parker says ahoy! He was six, and he's still proud of that one.", EggEffect.Parrot),
        new(Signature, "The captain's mark", "Someone signed the story under the ship. Give her name a tap.",
            "Marie tips her hat to ye.", EggEffect.Parrot),
        new(Helmsman, "Steady at the helm", $"Steer through {HelmTurns} jokes with the arrow keys.",
            "A true helmsman! The wheel answers to ye.", EggEffect.Rock),
        new(SeaLawyer, "Sea lawyer", "Read the ship's articles: the Terms, the Privacy sheet and the Cookies sheet, all three.",
            "Ye've read the small print. Every last word. Impressive, and a little worrying.", EggEffect.None),
        new(Kraken, "Release the Kraken", "Old gamers know the code: up, up, down, down, left, right, left, right, B, A.",
            "The Kraken rises from the deep!", EggEffect.Kraken),
        new(NightWatch, "Night watch", "Some jokes be best read when honest folk be asleep, between midnight and four.",
            "Ye keep the night watch. The moon thanks ye.", EggEffect.Rock),
        new(SevenSeas, "Sailed the seven seas", "See every joke on the ship. Every last one.",
            "Every joke seen! Ye've sailed the seven seas.", EggEffect.Kraken),
        new(Messenger, "Message in a bottle", "Pass a joke on: share one with a matey.",
            "A joke shared be a joke doubled. Thank ye!", EggEffect.Parrot),
        new(PirateDay, "Talk Like a Pirate Day", "Come aboard on the nineteenth of September, the holiest day of the pirate year.",
            "Happy Talk Like a Pirate Day, matey! Arrr!", EggEffect.Coins)
    ];

    public static Egg? Find(string id) => All.FirstOrDefault(e => e.Id == id);
}

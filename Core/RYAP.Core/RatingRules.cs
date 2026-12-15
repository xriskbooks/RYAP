namespace RYAP.Core;

/// <summary>A rating is 0 to 5 stars; 0 is the skull ("walk the plank").</summary>
public static class RatingRules
{
    public const int MinStars = 0;
    public const int MaxStars = 5;

    /// <summary>
    /// How many browsers on one network (one home, one office) count toward a joke's
    /// rating. Past that, a new voter there takes the place of that network's oldest vote,
    /// so clearing cookies over and over can't stack the score.
    /// </summary>
    public const int MaxVotersPerNetwork = 3;

    public static bool IsValid(int stars) => stars is >= MinStars and <= MaxStars;

    /// <summary>
    /// The whole number of stars an average rounds to, halves rounding up: 4.5 to 5 is five
    /// stars, 3.5 up to 4.5 is four, and under 0.5 is the skull. The bands never overlap, so
    /// a joke falls in exactly one.
    /// </summary>
    public static int Band(double average) =>
        Math.Clamp((int)Math.Floor(average + 0.5), MinStars, MaxStars);

    /// <summary>A band as a filter shows it: "★★★☆☆" for three stars, a skull for none.</summary>
    public static string BandLabel(int stars) => stars <= MinStars
        ? "☠ Walk the plank"
        : new string('★', Math.Min(stars, MaxStars)) + new string('☆', MaxStars - Math.Min(stars, MaxStars));
}

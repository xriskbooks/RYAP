namespace RYAP.Core;

/// <summary>Tellers' names the way a list sorts them: by last name.</summary>
public static class TellerNames
{
    private static readonly HashSet<string> Suffixes =
        new(["Jr", "Jr.", "Sr", "Sr.", "II", "III", "IV", "V"], StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The last name, or the whole name when it's one word ("Anonymous"). A suffix such as
    /// "Jr." isn't a last name, so the word before it is.
    /// </summary>
    public static string LastName(string name)
    {
        var words = Words(name);

        return words.Length switch
        {
            0 => "",
            1 => words[0],
            _ when Suffixes.Contains(words[^1]) => words[^2],
            _ => words[^1]
        };
    }

    /// <summary>"Marie Anne Chiment" as "Chiment, Marie Anne"; a one-word name as it is.</summary>
    public static string LastNameFirst(string name)
    {
        var words = Words(name);

        if (words.Length < 2)
            return string.Join(' ', words);

        var last = Array.LastIndexOf(words, LastName(name));
        var rest = words.Where((_, i) => i != last);

        return $"{words[last]}, {string.Join(' ', rest)}";
    }

    /// <summary>Compares names by last name, then the rest, ignoring case.</summary>
    public static IComparer<string> ByLastName { get; } = Comparer<string>.Create((a, b) =>
    {
        var byLast = StringComparer.OrdinalIgnoreCase.Compare(LastName(a), LastName(b));

        return byLast != 0 ? byLast : StringComparer.OrdinalIgnoreCase.Compare(LastNameFirst(a), LastNameFirst(b));
    });

    private static string[] Words(string name) =>
        (name ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
}

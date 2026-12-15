namespace RYAP.Core.Voyage;

/// <summary>
/// Watches keys pressed anywhere on the ship for the secret ones: "arrr" (three r's or more)
/// and the old cheat code. Feed it each key's name as the browser gives it ("a", "ArrowUp").
/// </summary>
public sealed class SecretKeys
{
    private static readonly string[] Code =
        ["ArrowUp", "ArrowUp", "ArrowDown", "ArrowDown", "ArrowLeft", "ArrowRight", "ArrowLeft", "ArrowRight", "b", "a"];

    private readonly List<string> keys = [];

    /// <summary>The egg a key completes, if any.</summary>
    public string? Press(string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        keys.Add(key.Length == 1 ? key.ToLowerInvariant() : key);

        if (keys.Count > Code.Length)
            keys.RemoveAt(0);

        if (keys.Count == Code.Length && keys.SequenceEqual(Code))
        {
            keys.Clear();
            return Eggs.Kraken;
        }

        if (keys.Count >= 4 && keys[^4] == "a" && keys[^3] == "r" && keys[^2] == "r" && keys[^1] == "r")
        {
            keys.Clear();
            return Eggs.Arrr;
        }

        return null;
    }
}

/// <summary>Counts things that happen in a hurry: true once <c>count</c> land inside <c>window</c>.</summary>
public sealed class Burst(int count, TimeSpan window)
{
    private readonly Queue<DateTimeOffset> times = new();

    public bool Add(DateTimeOffset at)
    {
        times.Enqueue(at);

        while (times.Count > 0 && at - times.Peek() > window)
            times.Dequeue();

        if (times.Count < count)
            return false;

        times.Clear();
        return true;
    }
}

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using RYAP.Core.Voyage;
using RYAP.Web.Client.Components;

namespace RYAP.Web.Client.Services;

/// <summary>
/// The visitor's captain's log (<see cref="ShipsLog"/>), kept in their browser's local storage
/// under <see cref="StorageKey"/>: never a cookie, never sent to the site. The ship's parts tell it
/// what the visitor does; it cheers (<see cref="News"/>) when that finds an egg or earns a rank.
/// Nothing happens until <see cref="LoadAsync"/>, which only runs once the page is interactive.
/// </summary>
public sealed class LogBook(IJSRuntime js) : IDisposable
{
    public const string StorageKey = "ryap-log";

    private readonly SecretKeys keys = new();
    private readonly Burst broadside = new(Eggs.BroadsideShots, Eggs.BroadsideWindow);
    private readonly List<int> early = [];
    private ShipsLog log = new();
    private DotNetObjectReference<LogBook>? self;
    private Task? loading;
    private int flagPokes;
    private int shipTaps;
    private int helmTurns;

    public bool Loaded { get; private set; }

    public ShipsLog Log => log;

    /// <summary>An egg found or a rank earned.</summary>
    public event Action<LogNews>? News;

    /// <summary>Anything in the log changed.</summary>
    public event Action? Changed;

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    /// <summary>Opens the log kept in this browser and starts listening for secret keys (once).</summary>
    public Task LoadAsync(int jokeCount, int rated) => loading ??= OpenAsync(jokeCount, rated);

    private async Task OpenAsync(int jokeCount, int rated)
    {

        log.JokeCount = jokeCount;

        try
        {
            if (await js.InvokeAsync<string?>("ryap.load", StorageKey) is { Length: > 0 } json
                && JsonSerializer.Deserialize(json, LogJson.Default.SavedLog) is { } saved)
            {
                log.Restore(saved.Seen ?? [], ParseEggs(saved.Eggs), saved.Read ?? []);
            }
        }
        catch (JsonException)
        {
            // A spoiled log starts afresh.
        }
        catch (JSException)
        {
            // No local storage (a private window, say): the log lasts this visit only.
        }

        Loaded = true;

        foreach (var jokeId in early)
            Publish(log.Saw(jokeId, Today));

        early.Clear();
        Publish(log.RatedJokes(rated, null, Today));
        Publish(log.Arrived(DateTime.Now));

        self ??= DotNetObjectReference.Create(this);

        try
        {
            await js.InvokeVoidAsync("ryap.listenKeys", self);
        }
        catch (JSException)
        {
            // Then the key eggs stay hidden.
        }

        Changed?.Invoke();
    }

    public void Saw(int jokeId)
    {
        if (Loaded)
            Publish(log.Saw(jokeId, Today));
        else
            early.Add(jokeId);
    }

    public void Rated(int count, int stars) => Publish(log.RatedJokes(count, stars, Today));

    public void Read(Sheet sheet) => Publish(log.Read(sheet.ToString().ToLowerInvariant(), Today));

    public void Searched(string words) => Publish(log.Hunted(words, Today));

    public void Found(string eggId) => Publish(log.Find(eggId, Today));

    public void Fired()
    {
        if (broadside.Add(DateTimeOffset.UtcNow))
            Found(Eggs.Broadside);
    }

    public void PokedFlag()
    {
        if (++flagPokes >= Eggs.FlagPokes)
            Found(Eggs.Colours);
    }

    public void TappedShip()
    {
        if (++shipTaps >= Eggs.ShipTaps)
            Found(Eggs.Polly);
    }

    public void Steered()
    {
        if (++helmTurns >= Eggs.HelmTurns)
            Found(Eggs.Helmsman);
    }

    /// <summary>A key pressed anywhere on the page (outside the boxes to type in), from site.js.</summary>
    [JSInvokable]
    public void Key(string key)
    {
        if (keys.Press(key) is { } eggId)
            Found(eggId);
    }

    /// <summary>Throws the log overboard: a fresh start, as if the visitor had never come aboard.</summary>
    public async Task ScrubAsync()
    {
        var jokeCount = log.JokeCount;
        var rated = log.Rated;

        log = new ShipsLog { JokeCount = jokeCount };
        log.RatedJokes(rated, null, Today);
        flagPokes = shipTaps = helmTurns = 0;

        try
        {
            await js.InvokeVoidAsync("ryap.forget", StorageKey);
        }
        catch (JSException)
        {
            // Nothing was kept.
        }

        Changed?.Invoke();
    }

    public void Dispose() => self?.Dispose();

    private void Publish(LogNews? news)
    {
        if (!Loaded)
            return;

        _ = SaveAsync();

        if (news is not null)
            News?.Invoke(news);

        Changed?.Invoke();
    }

    private async Task SaveAsync()
    {
        var saved = new SavedLog(
            [.. log.Seen.Order()],
            log.Found.ToDictionary(e => e.Key, e => e.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            [.. log.Papers]);

        try
        {
            await js.InvokeVoidAsync("ryap.save", StorageKey, JsonSerializer.Serialize(saved, LogJson.Default.SavedLog));
        }
        catch (JSException)
        {
            // The log lasts this visit only.
        }
    }

    private static Dictionary<string, DateOnly> ParseEggs(Dictionary<string, string>? eggs) =>
        (eggs ?? []).Where(e => DateOnly.TryParseExact(e.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .ToDictionary(e => e.Key, e => DateOnly.ParseExact(e.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture));
}

/// <summary>The log as local storage keeps it.</summary>
internal sealed record SavedLog(List<int>? Seen, Dictionary<string, string>? Eggs, List<string>? Read);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SavedLog))]
internal sealed partial class LogJson : JsonSerializerContext;

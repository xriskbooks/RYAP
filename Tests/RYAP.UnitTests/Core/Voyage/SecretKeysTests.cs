using RYAP.Core.Voyage;

namespace RYAP.UnitTests.Core.Voyage;

public sealed class SecretKeysTests
{
    private static readonly string[] CheatCode =
        ["ArrowUp", "ArrowUp", "ArrowDown", "ArrowDown", "ArrowLeft", "ArrowRight", "ArrowLeft", "ArrowRight", "B", "a"];

    [Fact]
    public void Press_FindsArrrAtItsThirdR()
    {
        var keys = new SecretKeys();

        string?[] found = [.. "xARrr".Select(c => keys.Press(c.ToString()))];

        found.ShouldBe([null, null, null, null, Eggs.Arrr]);
    }

    [Fact]
    public void Press_FindsTheKrakenAtTheEndOfTheCode()
    {
        var keys = new SecretKeys();

        var found = CheatCode.Select(keys.Press).ToList();

        found[^1].ShouldBe(Eggs.Kraken);
        found.Take(CheatCode.Length - 1).ShouldAllBe(f => f == null);
    }

    [Fact]
    public void Press_MissesACodeWithAWrongKey()
    {
        var keys = new SecretKeys();

        string[] wrong = [.. CheatCode[..^1], "c"];

        wrong.Select(keys.Press).ShouldAllBe(f => f == null);
    }

    [Fact]
    public void Burst_IsTrueOnceEnoughLandInsideTheWindow()
    {
        var burst = new Burst(3, TimeSpan.FromSeconds(2));
        var start = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

        burst.Add(start).ShouldBeFalse();
        burst.Add(start.AddSeconds(1)).ShouldBeFalse();
        burst.Add(start.AddSeconds(1.5)).ShouldBeTrue();
    }

    [Fact]
    public void Burst_ForgetsWhatFellOutOfTheWindow()
    {
        var burst = new Burst(3, TimeSpan.FromSeconds(2));
        var start = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

        burst.Add(start).ShouldBeFalse();
        burst.Add(start.AddSeconds(1)).ShouldBeFalse();
        burst.Add(start.AddSeconds(5)).ShouldBeFalse();
    }
}

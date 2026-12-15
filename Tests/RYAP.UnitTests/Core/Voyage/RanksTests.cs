using RYAP.Core.Voyage;

namespace RYAP.UnitTests.Core.Voyage;

public sealed class RanksTests
{
    [Fact]
    public void All_StartAtZeroAndClimb()
    {
        Ranks.All[0].Doubloons.ShouldBe(0);
        Ranks.All.Select(r => r.Doubloons).ShouldBeInOrder(SortDirection.Ascending);
        Ranks.All.Select(r => r.Doubloons).ShouldBeUnique();
    }

    [Fact]
    public void Of_IsTheHighestRankReached()
    {
        var bosun = Ranks.All.Single(r => r.Name == "Bosun");

        Ranks.Of(bosun.Doubloons).ShouldBe(bosun);
        Ranks.Of(bosun.Doubloons - 1).ShouldNotBe(bosun);
    }

    [Fact]
    public void Next_IsNullAtTheTop()
    {
        Ranks.Next(Ranks.All[^1].Doubloons).ShouldBeNull();
        Ranks.Next(0).ShouldBe(Ranks.All[1]);
    }

    [Fact]
    public void Doubloons_NeverGoNegative()
    {
        Ranks.Doubloons(-5, -5, -5).ShouldBe(0);
    }
}

using RYAP.Core;
using RYAP.Core.Voyage;

namespace RYAP.UnitTests.Core.Voyage;

public sealed class ShipsLogTests
{
    private const int JokeCount = 3;

    private static readonly DateOnly Today = new(2026, 12, 15);

    [Fact]
    public void Eggs_HaveAtLeastADozenWithUniqueIds()
    {
        Eggs.All.Count.ShouldBeGreaterThanOrEqualTo(12);
        Eggs.All.Select(e => e.Id).ShouldBeUnique();
    }

    [Fact]
    public void Doubloons_CountSeenRatedAndEggs()
    {
        var log = new ShipsLog { JokeCount = 100 };

        log.Saw(1, Today);
        log.Saw(2, Today);
        log.Saw(2, Today);
        log.RatedJokes(1, 4, Today);
        log.Find(Eggs.Arrr, Today);

        log.Doubloons.ShouldBe(2 * Ranks.PerJokeSeen + Ranks.PerJokeRated + Ranks.PerEgg);
    }

    [Fact]
    public void Find_CheersAnEggOnlyTheFirstTime()
    {
        var log = new ShipsLog();

        var first = log.Find(Eggs.Kraken, Today);
        var again = log.Find(Eggs.Kraken, Today);

        first.ShouldNotBeNull().Egg.ShouldNotBeNull().Id.ShouldBe(Eggs.Kraken);
        again.ShouldBeNull();
        log.Found[Eggs.Kraken].ShouldBe(Today);
    }

    [Fact]
    public void Find_IgnoresAnUnknownEgg()
    {
        var log = new ShipsLog();

        log.Find("no-such-egg", Today).ShouldBeNull();

        log.Found.ShouldBeEmpty();
    }

    [Fact]
    public void Find_PromotesWhenTheDoubloonsReachTheNextRank()
    {
        var log = new ShipsLog();

        var news = log.Find(Eggs.Arrr, Today).ShouldNotBeNull();

        news.Promotion.ShouldBe(Ranks.Of(Ranks.PerEgg));
        log.Rank.ShouldNotBe(Ranks.All[0]);
    }

    [Fact]
    public void Saw_FindsTheSevenSeasOnceEveryJokeIsSeen()
    {
        var log = new ShipsLog { JokeCount = JokeCount };

        log.Saw(1, Today);
        log.Saw(2, Today);
        var news = log.Saw(3, Today);

        news.ShouldNotBeNull().Egg.ShouldNotBeNull().Id.ShouldBe(Eggs.SevenSeas);
    }

    [Fact]
    public void RatedJokes_FindsThePlankForASkull()
    {
        var log = new ShipsLog();

        var news = log.RatedJokes(1, RatingRules.MinStars, Today);

        news.ShouldNotBeNull().Egg.ShouldNotBeNull().Id.ShouldBe(Eggs.Plank);
    }

    [Fact]
    public void RatedJokes_FindsTheCriticAfterEnoughRatings()
    {
        var log = new ShipsLog();

        log.RatedJokes(Eggs.CriticRatings - 1, 3, Today);
        log.Found.ShouldNotContainKey(Eggs.Critic);

        log.RatedJokes(Eggs.CriticRatings, 3, Today);
        log.Found.ShouldContainKey(Eggs.Critic);
    }

    [Fact]
    public void Read_FindsTheSeaLawyerOnlyAfterAllThreeArticles()
    {
        var log = new ShipsLog();

        log.Read("terms", Today).ShouldBeNull();
        log.Read("help", Today).ShouldBeNull();
        log.Read("privacy", Today).ShouldBeNull();
        var news = log.Read("cookies", Today);

        news.ShouldNotBeNull().Egg.ShouldNotBeNull().Id.ShouldBe(Eggs.SeaLawyer);
    }

    [Theory]
    [InlineData("parker", Eggs.Parker)]
    [InlineData(" PARKER ", Eggs.Parker)]
    [InlineData("treasure", Eggs.Treasure)]
    [InlineData("x marks the spot", Eggs.Treasure)]
    public void Hunted_FindsTheEggsHiddenInWords(string words, string egg)
    {
        var log = new ShipsLog();

        log.Hunted(words, Today);

        log.Found.ShouldContainKey(egg);
    }

    [Fact]
    public void Hunted_FindsNothingInOrdinaryWords()
    {
        var log = new ShipsLog();

        log.Hunted("park", Today).ShouldBeNull();
    }

    [Theory]
    [InlineData(2026, 9, 19, 14, Eggs.PirateDay)]
    [InlineData(2026, 12, 15, 2, Eggs.NightWatch)]
    public void Arrived_FindsTheEggsOfTheDayAndHour(int year, int month, int day, int hour, string egg)
    {
        var log = new ShipsLog();

        log.Arrived(new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Local));

        log.Found.ShouldContainKey(egg);
    }

    [Fact]
    public void Arrived_FindsNothingOnAnOrdinaryAfternoon()
    {
        var log = new ShipsLog();

        log.Arrived(new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Local)).ShouldBeNull();
    }

    [Fact]
    public void Clues_RevealMoreWithEachRankAndSkipFoundEggs()
    {
        var log = new ShipsLog();
        var before = log.Clues.Select(e => e.Id).ToList();

        log.Find(Eggs.All[0].Id, Today);

        before.Count.ShouldBe(Ranks.FirstClues);
        log.Clues.ShouldNotContain(Eggs.All[0]);
        log.Clues.Count().ShouldBe(Ranks.Clues(log.Doubloons));
        log.Clues.Count().ShouldBeGreaterThan(before.Count);
    }

    [Fact]
    public void Restore_BringsBackASavedLogWithoutCheering()
    {
        var log = new ShipsLog();

        log.Restore([1, 2], new Dictionary<string, DateOnly> { [Eggs.Arrr] = Today, ["gone"] = Today }, ["terms", "nonsense"]);

        log.Seen.Count.ShouldBe(2);
        log.Found.Keys.ShouldBe([Eggs.Arrr]);
        log.Papers.ShouldBe(["terms"]);
    }
}

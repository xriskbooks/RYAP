using RYAP.Core;

namespace RYAP.UnitTests.Core;

public sealed class JokeFilterTests
{
    private const string Question = "How does a pirate go on vacation?";
    private const string Answer = "In an R–V!";
    private const string AuthorName = "Calico Jack";
    private const string AuthorLocation = "Ramona, CA, US";
    private const int AddedYear = 2004;
    private const string OtherTeller = "Mary Read";

    private static readonly Joke unrated = AJoke(JokeRating.None);
    private static readonly Joke ratedThreeAndAHalf = AJoke(new JokeRating(2, 3.5));

    [Fact]
    public void Matches_EveryJokeWhenEmpty()
    {
        var filter = new JokeFilter { Words = "   " };

        filter.IsEmpty.ShouldBeTrue();
        filter.Matches(unrated).ShouldBeTrue();
        filter.Matches(ratedThreeAndAHalf).ShouldBeTrue();
    }

    [Theory]
    [InlineData("VACATION")]
    [InlineData("calico")]
    [InlineData("ramona")]
    [InlineData("jack pirate")]
    public void Matches_WordsFromAnyFieldIgnoringCase(string words)
    {
        var filter = new JokeFilter { Words = words };

        filter.Matches(unrated).ShouldBeTrue();
    }

    [Fact]
    public void Matches_AHyphenAgainstTheDashInAJoke()
    {
        var filter = new JokeFilter { Words = "r-v" };

        filter.Matches(unrated).ShouldBeTrue();
    }

    [Fact]
    public void Matches_NothingUnlessEveryWordIsFound()
    {
        var filter = new JokeFilter { Words = "pirate parrot" };

        filter.Matches(unrated).ShouldBeFalse();
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(3, false)]
    [InlineData(5, false)]
    public void Matches_RatedJokesWhoseAverageRoundsToStars(int stars, bool expected)
    {
        var filter = new JokeFilter { Stars = stars };

        filter.Matches(ratedThreeAndAHalf).ShouldBe(expected);
        filter.Matches(unrated).ShouldBeFalse();
    }

    [Fact]
    public void Matches_OnlyUnratedJokesWhenAsked()
    {
        var filter = new JokeFilter { Unrated = true };

        filter.Matches(unrated).ShouldBeTrue();
        filter.Matches(ratedThreeAndAHalf).ShouldBeFalse();
    }

    [Theory]
    [InlineData(AddedYear, true)]
    [InlineData(AddedYear + 1, false)]
    public void Matches_JokesAddedInTheYear(int year, bool expected)
    {
        var filter = new JokeFilter { Year = year };

        filter.Matches(unrated).ShouldBe(expected);
    }

    [Theory]
    [InlineData("vacation", null, AddedYear, true)]
    [InlineData("calico ramona", 4, AddedYear, true)]
    [InlineData("vacation", 3, null, false)]
    [InlineData("vacation", null, AddedYear + 1, false)]
    [InlineData("parrot", null, null, false)]
    public void Matches_ACrewJokeTheSameWay(string words, int? stars, int? year, bool expected)
    {
        var filter = new JokeFilter { Words = words, Stars = stars, Year = year };
        var crewJoke = new ModeratedJoke(1, Question, Answer, AuthorName, AuthorLocation, null,
            new DateOnly(AddedYear, 2, 7), JokeStatus.Submitted, ratedThreeAndAHalf.Rating);

        filter.Matches(crewJoke).ShouldBe(expected);
    }

    [Theory]
    [InlineData(AuthorName, true)]
    [InlineData("CALICO JACK", true)]
    [InlineData("Anne Bonny", false)]
    public void Matches_JokesByAnyTickedTeller(string teller, bool expected)
    {
        var filter = new JokeFilter { Tellers = [teller, OtherTeller] };

        filter.IsEmpty.ShouldBeFalse();
        filter.Matches(unrated).ShouldBe(expected);
    }

    [Fact]
    public void Matches_AllTheFiltersTogether()
    {
        var filter = new JokeFilter { Words = "vacation", Stars = 4, Year = AddedYear, Tellers = [AuthorName] };

        filter.Matches(ratedThreeAndAHalf).ShouldBeTrue();
        (filter with { Tellers = [OtherTeller] }).Matches(ratedThreeAndAHalf).ShouldBeFalse();
    }

    private static Joke AJoke(JokeRating rating) =>
        new(1, Question, Answer, AuthorName, AuthorLocation, new DateOnly(AddedYear, 2, 7), rating);
}

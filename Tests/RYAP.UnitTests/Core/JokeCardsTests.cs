using RYAP.Core;

namespace RYAP.UnitTests.Core;

public sealed class JokeCardsTests
{
    private const int JokeId = 42;
    private const string Question = "How does a pirate go on vacation?";

    [Fact]
    public void Version_IsTheSameEveryTime()
    {
        JokeCards.Version(Question).ShouldBe(JokeCards.Version(Question));
        JokeCards.Version(Question).Length.ShouldBe(8);
    }

    [Fact]
    public void Version_ChangesWithTheSetup()
    {
        JokeCards.Version(Question).ShouldNotBe(JokeCards.Version(Question + " "));
    }

    [Fact]
    public void Page_AndPicture_NameTheJoke()
    {
        JokeCards.Page(JokeId).ShouldBe("jokes/42");
        JokeCards.Picture(JokeId, Question).ShouldBe($"og/jokes/42.jpg?v={JokeCards.Version(Question)}");
    }
}

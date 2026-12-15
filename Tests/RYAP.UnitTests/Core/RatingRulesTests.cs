using RYAP.Core;

namespace RYAP.UnitTests.Core;

public sealed class RatingRulesTests
{
    [Theory]
    [InlineData(0.0, 0)]
    [InlineData(0.49, 0)]
    [InlineData(0.5, 1)]
    [InlineData(3.49, 3)]
    [InlineData(3.5, 4)]
    [InlineData(4.49, 4)]
    [InlineData(4.5, 5)]
    [InlineData(5.0, 5)]
    public void Band_RoundsHalvesUp(double average, int expected)
    {
        RatingRules.Band(average).ShouldBe(expected);
    }

    [Theory]
    [InlineData(5, "★★★★★")]
    [InlineData(3, "★★★☆☆")]
    [InlineData(1, "★☆☆☆☆")]
    public void BandLabel_FillsThatManyStars(int stars, string expected)
    {
        RatingRules.BandLabel(stars).ShouldBe(expected);
    }

    [Fact]
    public void BandLabel_IsTheSkullForNone()
    {
        RatingRules.BandLabel(RatingRules.MinStars).ShouldStartWith("☠");
    }
}

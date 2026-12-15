using RYAP.Core;
using RYAP.Web.Sharing;
using SkiaSharp;

namespace RYAP.UnitTests.Web;

public sealed class JokeCardPainterTests
{
    private const string Short = "How does a pirate go on vacation?";

    [Theory]
    [InlineData(Short)]
    [InlineData("If the pirate had stayed in the R–my, where would he have been buried when he died?")]
    public void Paint_MakesAJpegTheSizeLinkPreviewsWant(string question)
    {
        var jpeg = JokeCardPainter.Paint(question);

        using var image = SKBitmap.Decode(jpeg);
        image.ShouldNotBeNull();
        image.Width.ShouldBe(JokeCards.Width);
        image.Height.ShouldBe(JokeCards.Height);
        jpeg[..2].ShouldBe(new byte[] { 0xFF, 0xD8 });
    }

    [Fact]
    public void Paint_StillFitsASetupFarTooLongForTheSail()
    {
        var question = string.Join(' ', Enumerable.Repeat("Arrr, matey, what be the longest setup ever told?", 12));

        var jpeg = JokeCardPainter.Paint(question);

        jpeg.Length.ShouldBeGreaterThan(1000);
    }
}

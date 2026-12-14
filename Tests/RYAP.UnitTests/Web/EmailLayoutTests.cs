using RYAP.Web.Notifications;

namespace RYAP.UnitTests.Web;

public sealed class EmailLayoutTests
{
    private const string Body = "<p>Ahoy, crew!</p>";
    private const string Subject = "A message in a bottle from Anne <Bonny>";
    private static readonly Uri Site = new("https://ryouapirate.test/");

    [Fact]
    public void Wrap_PutsTheWordingOnTheSailBelowTheCaptain()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        var order = new[]
        {
            $"cid:{EmailLayout.CaptainId}",
            $"cid:{EmailLayout.TitleId}",
            $"cid:{EmailLayout.SailTopId}",
            "Ahoy, crew!",
            $"cid:{EmailLayout.SailBottomId}"
        }.Select(part => html.IndexOf(part, StringComparison.Ordinal)).ToList();
        order.ShouldAllBe(i => i >= 0);
        order.ShouldBe(order.Order());
    }

    [Fact]
    public void Wrap_LaysTheBattensBehindTheWordingFromTheSite()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        html.ShouldContain("background=\"https://ryouapirate.test/email/sail-canvas.png\"");
        html.ShouldContain("background-image:url('https://ryouapirate.test/email/sail-canvas.png');background-repeat:repeat-y");
    }

    [Fact]
    public void Wrap_LeavesPlainCanvasWithoutASite()
    {
        var html = EmailLayout.Wrap(Body, Subject, siteUrl: null);

        html.ShouldNotContain("sail-canvas.png");
        html.ShouldContain("background-color:#fff8e9");
    }

    [Fact]
    public void Wrap_LinksTheTitleToTheSite()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        html.ShouldContain($"<a href=\"{Site.AbsoluteUri}\"><img src=\"cid:{EmailLayout.TitleId}\"");
    }

    [Fact]
    public void Wrap_LeavesTheTitleUnlinkedWithoutASite()
    {
        var html = EmailLayout.Wrap(Body, Subject, siteUrl: null);

        html.ShouldNotContain("<a href=");
        html.ShouldContain("Ahoy, crew!");
    }

    [Fact]
    public void Wrap_EncodesTheSubject()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        html.ShouldContain("<title>A message in a bottle from Anne &lt;Bonny&gt;</title>");
    }

    [Fact]
    public void Images_CarryEveryPictureTheLayoutShows()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        EmailLayout.Images.Select(i => i.ContentId).ShouldBe(
            [EmailLayout.CaptainId, EmailLayout.TitleId, EmailLayout.SailTopId, EmailLayout.SailBottomId]);
        EmailLayout.Images.ShouldAllBe(i => i.Content.Length > 1000 && html.Contains($"cid:{i.ContentId}"));
    }

    [Fact]
    public void Images_AreWhatTheySayTheyAre()
    {
        foreach (var image in EmailLayout.Images)
        {
            var jpeg = image.Content[0] == 0xFF && image.Content[1] == 0xD8;
            var png = image.Content[0] == 0x89 && image.Content[1] == (byte)'P';

            (image.ContentType == "image/jpeg" ? jpeg : png).ShouldBeTrue(image.FileName);
        }
    }
}

using RYAP.Web.Notifications;

namespace RYAP.UnitTests.Web;

public sealed class EmailLayoutTests
{
    private const string Body = "<p>Ahoy, crew!</p>";
    private const string Subject = "A message in a bottle from Anne <Bonny>";
    private static readonly Uri Site = new("https://ryouapirate.test/");

    [Fact]
    public void Wrap_PutsTheWordingBetweenTheTitleAndTheShip()
    {
        var html = EmailLayout.Wrap(Body, Subject, Site);

        var title = html.IndexOf($"cid:{EmailLayout.TitleId}", StringComparison.Ordinal);
        var body = html.IndexOf(Body, StringComparison.Ordinal);
        var ship = html.IndexOf($"cid:{EmailLayout.ShipId}", StringComparison.Ordinal);
        title.ShouldBeGreaterThan(-1);
        body.ShouldBeGreaterThan(title);
        ship.ShouldBeGreaterThan(body);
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
        html.ShouldContain($"cid:{EmailLayout.TitleId}");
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

        EmailLayout.Images.Select(i => i.ContentId).ShouldBe([EmailLayout.TitleId, EmailLayout.ShipId]);
        EmailLayout.Images.ShouldAllBe(i => i.ContentType == "image/jpeg" && i.Content.Length > 1000);
        EmailLayout.Images.ShouldAllBe(i => html.Contains($"cid:{i.ContentId}"));
    }

    [Fact]
    public void Images_AreJpegs()
    {
        EmailLayout.Images.ShouldAllBe(i => i.Content[0] == 0xFF && i.Content[1] == 0xD8);
    }
}

using System.Net;

namespace RYAP.Web.Notifications;

/// <summary>A picture that travels inside an email and shows in its HTML part as <c>cid:ContentId</c>.</summary>
internal sealed record InlineImage(string ContentId, string FileName, string ContentType, byte[] Content);

/// <summary>
/// Dresses an email's HTML part like the site: the title banner on top, the wording on a sheet of
/// paper, and the ship below, all on the site's parchment. The pictures go inside the email rather
/// than being fetched from the site, so they show even where a mail app blocks outside images.
/// Tables and inline styles, because that's all many mail apps understand.
/// </summary>
internal static class EmailLayout
{
    public const string TitleId = "ryap-title";
    public const string ShipId = "ryap-ship";

    private const string Page = "#fdedcb";
    private const string Paper = "#fffdf5";
    private const string Ink = "#1d1d1b";

    /// <summary>The pictures every email carries.</summary>
    public static IReadOnlyList<InlineImage> Images { get; } =
    [
        Load(TitleId, "title.jpg"),
        Load(ShipId, "ship.jpg")
    ];

    /// <summary>The whole HTML part around an email's rendered wording.</summary>
    public static string Wrap(string body, string subject, Uri? siteUrl)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(subject);

        var title = $"""<img src="cid:{TitleId}" width="480" alt="R-You a pirate?" style="display:block;width:100%;max-width:480px;height:auto;border:0;margin:0 auto">""";

        if (siteUrl is not null)
            title = $"""<a href="{WebUtility.HtmlEncode(siteUrl.AbsoluteUri)}">{title}</a>""";

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <meta name="color-scheme" content="light">
            <meta name="supported-color-schemes" content="light">
            <title>{WebUtility.HtmlEncode(subject)}</title>
            </head>
            <body style="margin:0;padding:0;background:{Page}">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background:{Page}">
            <tr><td align="center" style="padding:24px 12px">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:600px">
            <tr><td align="center" style="padding:0 0 16px">{title}</td></tr>
            <tr><td style="background:{Paper};border:2px solid {Ink};border-radius:12px;padding:20px 24px">{body}</td></tr>
            <tr><td align="center" style="padding:16px 0 0"><img src="cid:{ShipId}" width="240" alt="" style="display:block;width:240px;max-width:60%;height:auto;border:0;margin:0 auto"></td></tr>
            </table>
            </td></tr>
            </table>
            </body>
            </html>
            """;
    }

    private static InlineImage Load(string contentId, string fileName)
    {
        var name = $"RYAP.Web.Notifications.Images.{fileName}";

        using var stream = typeof(EmailLayout).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The email picture {name} isn't built into the app.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);

        return new InlineImage(contentId, fileName, "image/jpeg", copy.ToArray());
    }
}

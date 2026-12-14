using System.Net;

namespace RYAP.Web.Notifications;

/// <summary>A picture that travels inside an email and shows in its HTML part as <c>cid:ContentId</c>.</summary>
internal sealed record InlineImage(string ContentId, string FileName, string ContentType, byte[] Content);

/// <summary>
/// Dresses an email's HTML part like the site: the captain hollering "R-You a pirate?", and the
/// wording on a sail between its yard and boom, as on the ship. The sail's middle is a strip of
/// canvas that repeats down the page, so it stretches to however long the wording runs.
/// </summary>
/// <remarks>
/// The captain, the callout and the sail's two ends travel inside the email, so they show even
/// where a mail app blocks outside images. The canvas strip is a background, and mail apps only
/// fetch backgrounds from the web, so it comes from the site; without it the sail is plain
/// canvas. Tables and inline styles, because that's all many mail apps understand.
/// </remarks>
internal static class EmailLayout
{
    public const string TitleId = "ryap-title";
    public const string CaptainId = "ryap-captain";
    public const string SailTopId = "ryap-sail-top";
    public const string SailBottomId = "ryap-sail-bottom";

    /// <summary>The sail's canvas strip, on the site.</summary>
    public const string CanvasPath = "email/sail-canvas.png";

    private const string Page = "#fdedcb";
    private const string Canvas = "#fff8e9";
    private const string Ink = "#1d1d1b";

    // The sail's ends are drawn 560 wide, with the cloth's sides inked at 41 and 519: the middle
    // matches them with a 40-wide gap each side and 2px ink edges. Percentages keep them lined up
    // when a phone shrinks the email.
    private const int Width = 560;
    private const string Gap = "7.143%";

    /// <summary>The pictures every email carries.</summary>
    public static IReadOnlyList<InlineImage> Images { get; } =
    [
        Load(CaptainId, "captain.jpg", "image/jpeg"),
        Load(TitleId, "title.jpg", "image/jpeg"),
        Load(SailTopId, "sail-top.png", "image/png"),
        Load(SailBottomId, "sail-bottom.png", "image/png")
    ];

    /// <summary>The whole HTML part around an email's rendered wording.</summary>
    public static string Wrap(string body, string subject, Uri? siteUrl)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(subject);

        var title = $"""<img src="cid:{TitleId}" width="400" alt="R-You a pirate?" style="display:block;width:100%;max-width:400px;height:auto;border:0">""";

        if (siteUrl is not null)
            title = $"""<a href="{WebUtility.HtmlEncode(siteUrl.AbsoluteUri)}">{title}</a>""";

        var canvas = siteUrl is null ? "" : WebUtility.HtmlEncode(new Uri(siteUrl, CanvasPath).AbsoluteUri);
        var canvasAttribute = canvas.Length == 0 ? "" : $""" background="{canvas}" """;
        var canvasStyle = canvas.Length == 0 ? Canvas : $"{Canvas} url('{canvas}') repeat-y center top / 100% auto";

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
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="{Page}" style="background:{Page}">
            <tr><td align="center" style="padding:20px 10px 28px">
            <table role="presentation" width="{Width}" cellpadding="0" cellspacing="0" border="0" style="width:{Width}px;max-width:100%">
            <tr><td style="padding:0 0 1px">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0"><tr>
            <td width="23%" valign="bottom" style="width:23%"><img src="cid:{CaptainId}" width="130" alt="The captain" style="display:block;width:100%;max-width:130px;height:auto;border:0"></td>
            <td valign="middle" style="padding:0 0 18px 6px">{title}</td>
            </tr></table>
            </td></tr>
            <tr><td><img src="cid:{SailTopId}" width="{Width}" alt="" style="display:block;width:100%;height:auto;border:0"></td></tr>
            <tr><td>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0"><tr>
            <td width="{Gap}" style="width:{Gap};font-size:0;line-height:0">&nbsp;</td>
            <td bgcolor="{Canvas}"{canvasAttribute}style="background:{canvasStyle};border-left:2px solid {Ink};border-right:2px solid {Ink};padding:8px 28px 14px">{body}</td>
            <td width="{Gap}" style="width:{Gap};font-size:0;line-height:0">&nbsp;</td>
            </tr></table>
            </td></tr>
            <tr><td><img src="cid:{SailBottomId}" width="{Width}" alt="" style="display:block;width:100%;height:auto;border:0"></td></tr>
            </table>
            </td></tr>
            </table>
            </body>
            </html>
            """;
    }

    private static InlineImage Load(string contentId, string fileName, string contentType)
    {
        var name = $"RYAP.Web.Notifications.Images.{fileName}";

        using var stream = typeof(EmailLayout).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The email picture {name} isn't built into the app.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);

        return new InlineImage(contentId, fileName, contentType, copy.ToArray());
    }
}

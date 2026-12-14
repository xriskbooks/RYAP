using System.Net;

namespace RYAP.Web.Notifications;

/// <summary>A picture that travels inside an email and shows in its HTML part as <c>cid:ContentId</c>.</summary>
internal sealed record InlineImage(string ContentId, string FileName, string ContentType, byte[] Content);

/// <summary>
/// Dresses an email's HTML part like the site: the captain hollering "R-You a pirate?", and the
/// wording on a sail between its yard and boom, as on the ship. The sail's middle is canvas with
/// inked edges, so it stretches to however long the wording runs.
/// </summary>
/// <remarks>
/// The pictures travel inside the email. The faint battens are the one exception: they repeat
/// evenly behind the wording, which only a background can do, and mail apps fetch backgrounds
/// only from the web, so they come from the site. Many mail apps (Outlook, several phone apps)
/// never draw backgrounds; there the sail is plain canvas, which the flat ends still meet.
/// Tables and inline styles, because that's all many mail apps understand.
/// </remarks>
internal static class EmailLayout
{
    public const string TitleId = "ryap-title";
    public const string CaptainId = "ryap-captain";
    public const string SailTopId = "ryap-sail-top";
    public const string SailBottomId = "ryap-sail-bottom";

    /// <summary>The sail's faint battens, a strip that repeats down it, on the site.</summary>
    public const string CanvasPath = "email/sail-canvas.png";

    private const string Page = "#fdedcb";
    private const string Canvas = "#fff8e9";
    private const string Ink = "#1d1d1b";

    // The sail's ends are drawn 560 wide, with the cloth's sides inked at 41 and 519: the middle
    // matches them with a 40-wide gap each side and 2px ink edges. Percentages keep them lined up
    // when a phone shrinks the email.
    private const int Width = 560;
    private const string Gap = "7.143%";

    // A cell that holds only a picture: no line box around it, so no stray gap under it.
    private const string PictureCell = "font-size:0;line-height:0";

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

        // Longhand, so a mail app that balks at one part (the size, say) still keeps the rest.
        var battens = siteUrl is null ? null : WebUtility.HtmlEncode(new Uri(siteUrl, CanvasPath).AbsoluteUri);
        var battensAttribute = battens is null ? "" : $""" background="{battens}" """.TrimEnd();
        var battensStyle = battens is null
            ? ""
            : $"background-image:url('{battens}');background-repeat:repeat-y;background-position:center top;background-size:100% auto;";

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
            <!--[if mso]><table role="presentation" width="{Width}" cellpadding="0" cellspacing="0" border="0"><tr><td><![endif]-->
            <table role="presentation" width="{Width}" cellpadding="0" cellspacing="0" border="0" style="width:100%;max-width:{Width}px;table-layout:fixed">
            <tr><td style="padding:0 0 1px">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="table-layout:fixed"><tr>
            <td width="23%" valign="bottom" style="width:23%;{PictureCell}"><img src="cid:{CaptainId}" width="130" alt="The captain" style="display:block;width:100%;max-width:130px;height:auto;border:0"></td>
            <td valign="middle" style="padding:0 0 18px 6px;{PictureCell}">{title}</td>
            </tr></table>
            </td></tr>
            <tr><td style="{PictureCell}"><img src="cid:{SailTopId}" width="{Width}" alt="" style="display:block;width:100%;height:auto;border:0"></td></tr>
            <tr><td>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="table-layout:fixed"><tr>
            <td width="{Gap}" style="width:{Gap};{PictureCell}">&nbsp;</td>
            <td bgcolor="{Canvas}"{battensAttribute} style="background-color:{Canvas};{battensStyle}border-left:2px solid {Ink};border-right:2px solid {Ink};padding:8px 28px 14px">{body}</td>
            <td width="{Gap}" style="width:{Gap};{PictureCell}">&nbsp;</td>
            </tr></table>
            </td></tr>
            <tr><td style="{PictureCell}"><img src="cid:{SailBottomId}" width="{Width}" alt="" style="display:block;width:100%;height:auto;border:0"></td></tr>
            </table>
            <!--[if mso]></td></tr></table><![endif]-->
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

using RYAP.Core;
using SkiaSharp;

namespace RYAP.Web.Sharing;

/// <summary>
/// Paints the picture a link to a joke shows in chats and feeds (Open Graph, 1200 by 630): the
/// "R-You a pirate?" bubble across the top, the captain at his wheel, and the joke's setup on a
/// sail between its yard and boom, the same pieces the emails use. Never the zinger: that's
/// what the link is for.
/// </summary>
internal static class JokeCardPainter
{
    private const int W = JokeCards.Width;
    private const int H = JokeCards.Height;

    // The sail's ends are 1120 wide, with the cloth's sides inked from 82 to 1038.
    private const float SailArt = 1120;
    private const float ClothLeft = 82;
    private const float ClothRight = 1038;

    // Where the sail goes on the card, and how much of each end is cloth.
    private const float SailX = 350;
    private const float SailWidth = 830;
    private const float SailTop = 140;
    private const float SailBottom = 618;
    private const float TopClothFrom = 82;     // of the top end's 144 rows
    private const float BottomClothTo = 52;    // of the bottom end's 132 rows

    private const float MaxType = 64;
    private const float MinType = 30;
    private const int Quality = 88;
    private const float NudgeType = 28;

    private static readonly SKColor Page = SKColor.Parse("#fdedcb");
    private static readonly SKColor Canvas = SKColor.Parse("#fff8e9");
    private static readonly SKColor Ink = SKColor.Parse("#1d1d1b");
    private static readonly SKColor InkSoft = SKColor.Parse("#5a4d3c");
    private static readonly SKColor Red = SKColor.Parse("#b8262c");

    // Hand-lettered faces, best first: Comic Neue in the container, the site's own hand on Windows.
    private static readonly string[] Hands = ["Comic Neue", "Segoe Print", "Comic Sans MS", "Chalkboard SE"];

    private static readonly Lazy<Art> Pieces = new(Art.Load);

    /// <summary>The picture for a joke's setup, as a JPEG.</summary>
    public static byte[] Paint(string question)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);

        var art = Pieces.Value;
        var info = new SKImageInfo(W, H, SKColorType.Rgba8888, SKAlphaType.Premul);

        using var surface = SKSurface.Create(info);
        var canvas = surface.Canvas;
        canvas.Clear(Page);

        using var sampling = new SKPaint { IsAntialias = true };
        var smooth = new SKSamplingOptions(SKCubicResampler.Mitchell);

        // The bubble, across the top.
        var titleWidth = 700f;
        var titleHeight = titleWidth * art.Title.Height / art.Title.Width;
        Feathered(canvas, art.Title, SKRect.Create((W - titleWidth) / 2, 10, titleWidth, titleHeight), 18, smooth, sampling);

        // The captain, bottom left.
        var captainHeight = 400f;
        var captainWidth = captainHeight * art.Captain.Width / art.Captain.Height;
        Feathered(canvas, art.Captain, SKRect.Create(20, H - captainHeight - 14, captainWidth, captainHeight), 26, smooth, sampling);

        // The sail: its yard and boom, with canvas between whose inked sides meet theirs.
        var scale = SailWidth / SailArt;
        var topHeight = art.SailTop.Height * scale;
        var bottomHeight = art.SailBottom.Height * scale;
        var left = SailX + ClothLeft * scale;
        var right = SailX + ClothRight * scale;

        using (var cloth = new SKPaint { Color = Canvas })
            canvas.DrawRect(SKRect.Create(left, SailTop + topHeight - 2, right - left, SailBottom - bottomHeight - SailTop - topHeight + 4), cloth);

        using (var edge = new SKPaint { Color = Ink, StrokeWidth = 4 * scale + 1, IsAntialias = true })
        {
            canvas.DrawLine(left, SailTop + topHeight - 2, left, SailBottom - bottomHeight + 2, edge);
            canvas.DrawLine(right, SailTop + topHeight - 2, right, SailBottom - bottomHeight + 2, edge);
        }

        canvas.DrawImage(art.SailTop, SKRect.Create(SailX, SailTop, SailWidth, topHeight), smooth, sampling);
        canvas.DrawImage(art.SailBottom, SKRect.Create(SailX, SailBottom - bottomHeight, SailWidth, bottomHeight), smooth, sampling);

        // The words, on the cloth.
        var area = new SKRect(
            left + 34,
            SailTop + TopClothFrom * scale + 18,
            right - 34,
            SailBottom - bottomHeight + BottomClothTo * scale - 14);

        Write(canvas, area, question);

        using var image = surface.Snapshot();
        using var jpeg = image.Encode(SKEncodedImageFormat.Jpeg, Quality);

        return jpeg.ToArray();
    }

    // "Q:" in red and the setup in ink, as large as fits, centred; a nudge to open the chest beneath.
    private static void Write(SKCanvas canvas, SKRect area, string question)
    {
        using var typeface = Hand(bold: true);
        using var soft = Hand(bold: false);
        using var nudgeFont = new SKFont(soft, NudgeType) { Subpixel = true };
        using var ink = new SKPaint { Color = Ink, IsAntialias = true };
        using var red = new SKPaint { Color = Red, IsAntialias = true };
        using var inkSoft = new SKPaint { Color = InkSoft, IsAntialias = true };

        const string Nudge = "Open the chest fer the zinger at ryouapirate.com";

        // The nudge shrinks to fit the cloth, whatever hand this machine has.
        if (nudgeFont.MeasureText(Nudge) is var nudgeWidth && nudgeWidth > area.Width)
            nudgeFont.Size *= area.Width / nudgeWidth;

        var nudgeSpace = nudgeFont.Spacing * 1.6f;
        var room = area.Height - nudgeSpace;

        string[] words = ["Q:", .. question.Split(' ', StringSplitOptions.RemoveEmptyEntries)];

        SKFont? font = null;
        List<List<string>> lines = [];

        for (var size = MaxType; size >= MinType; size -= 2)
        {
            font?.Dispose();
            font = new SKFont(typeface, size) { Subpixel = true };
            lines = Wrap(words, font, area.Width);

            if (lines.Count * font.Spacing <= room)
                break;
        }

        // Still too long at the smallest size: as many lines as fit, the last one trailing off.
        var most = Math.Max(1, (int)(room / font!.Spacing));

        if (lines.Count > most)
        {
            lines = lines[..most];
            lines[^1].Add("…");
        }

        var blockHeight = lines.Count * font.Spacing + nudgeSpace;
        var y = area.Top + (area.Height - blockHeight) / 2 - font.Metrics.Ascent;
        var space = font.MeasureText(" ");

        foreach (var line in lines)
        {
            var width = line.Sum(w => font.MeasureText(w)) + space * (line.Count - 1);
            var x = area.Left + (area.Width - width) / 2;

            foreach (var word in line)
            {
                canvas.DrawText(word, x, y, SKTextAlign.Left, font, word == "Q:" ? red : ink);
                x += font.MeasureText(word) + space;
            }

            y += font.Spacing;
        }

        var nudgeY = y - font.Spacing + font.Metrics.Descent + nudgeSpace;
        canvas.DrawText(Nudge, area.MidX, Math.Min(nudgeY, area.Bottom - nudgeFont.Metrics.Descent), SKTextAlign.Center, nudgeFont, inkSoft);

        font.Dispose();
    }

    // The JPEG pictures have a paper of their own a shade off the card's: fade their edges into it.
    private static void Feathered(SKCanvas canvas, SKImage image, SKRect dest, float feather, SKSamplingOptions smooth, SKPaint paint)
    {
        canvas.SaveLayer(dest, null);
        canvas.DrawImage(image, dest, smooth, paint);

        SKColor[] fade = [SKColors.Transparent, SKColors.Black, SKColors.Black, SKColors.Transparent];
        float[] across = [0, feather / dest.Width, 1 - feather / dest.Width, 1];
        float[] down = [0, feather / dest.Height, 1 - feather / dest.Height, 1];

        using var sideways = SKShader.CreateLinearGradient(new SKPoint(dest.Left, 0), new SKPoint(dest.Right, 0), fade, across, SKShaderTileMode.Clamp);
        using var upright = SKShader.CreateLinearGradient(new SKPoint(0, dest.Top), new SKPoint(0, dest.Bottom), fade, down, SKShaderTileMode.Clamp);
        using var mask = SKShader.CreateCompose(sideways, upright, SKBlendMode.Modulate);
        using var keep = new SKPaint { Shader = mask, BlendMode = SKBlendMode.DstIn };

        canvas.DrawRect(dest, keep);
        canvas.Restore();
    }

    private static List<List<string>> Wrap(string[] words, SKFont font, float width)
    {
        var space = font.MeasureText(" ");
        List<List<string>> lines = [[]];
        var used = 0f;

        foreach (var word in words)
        {
            var size = font.MeasureText(word);

            if (lines[^1].Count > 0 && used + space + size > width)
            {
                lines.Add([]);
                used = 0;
            }

            used += (lines[^1].Count > 0 ? space : 0) + size;
            lines[^1].Add(word);
        }

        return lines;
    }

    private static SKTypeface Hand(bool bold)
    {
        var style = bold ? SKFontStyle.Bold : SKFontStyle.Normal;

        foreach (var family in Hands)
        {
            if (SKFontManager.Default.MatchFamily(family, style) is { } face)
                return face;
        }

        return SKTypeface.FromFamilyName(null, style) ?? SKTypeface.Default;
    }

    private sealed record Art(SKImage Title, SKImage Captain, SKImage SailTop, SKImage SailBottom)
    {
        public static Art Load() => new(
            Picture("title.jpg"), Picture("captain.jpg"), Picture("sail-top.png"), Picture("sail-bottom.png"));

        // The emails' pictures, built into the app.
        private static SKImage Picture(string fileName)
        {
            var name = $"RYAP.Web.Notifications.Images.{fileName}";

            using var stream = typeof(JokeCardPainter).Assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"The picture {name} isn't built into the app.");

            return SKImage.FromEncodedData(stream)
                ?? throw new InvalidOperationException($"The picture {name} couldn't be read.");
        }
    }
}

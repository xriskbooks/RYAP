using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RYAP.Web.Notifications;

namespace RYAP.UnitTests.Web;

public sealed class ResendEmailSenderTests : IDisposable
{
    private const string From = "R-You A Pirate <ahoy@ryouapirate.test>";
    private const string To = "crew@ryouapirate.test";
    private const string ReplyTo = "anne@example.com";
    private const string ContentId = "ryap-title";
    private const string FileName = "title.jpg";
    private static readonly byte[] Picture = [0xFF, 0xD8, 0xFF, 0xE0];

    private readonly Capture capture = new();

    [Fact]
    public async Task SendAsync_SendsThePicturesAsInlineAttachments()
    {
        var message = Message() with { Images = [new InlineImage(ContentId, FileName, "image/jpeg", Picture)] };

        (await SendAsync(message)).ShouldBeTrue();

        var attachment = capture.Body.GetProperty("attachments").EnumerateArray().ShouldHaveSingleItem();
        attachment.GetProperty("content").GetString().ShouldBe(Convert.ToBase64String(Picture));
        attachment.GetProperty("filename").GetString().ShouldBe(FileName);
        attachment.GetProperty("content_type").GetString().ShouldBe("image/jpeg");
        attachment.GetProperty("content_id").GetString().ShouldBe(ContentId);
    }

    [Fact]
    public async Task SendAsync_SendsBothParts()
    {
        (await SendAsync(Message())).ShouldBeTrue();

        capture.Body.GetProperty("html").GetString().ShouldBe("<p>Ahoy</p>");
        capture.Body.GetProperty("text").GetString().ShouldBe("Ahoy");
        capture.Body.GetProperty("reply_to").GetString().ShouldBe(ReplyTo);
    }

    [Fact]
    public async Task SendAsync_LeavesOutAttachmentsWhenThereAreNone()
    {
        (await SendAsync(Message())).ShouldBeTrue();

        capture.Body.TryGetProperty("attachments", out _).ShouldBeFalse();
    }

    public void Dispose() => capture.Dispose();

    private static EmailMessage Message() =>
        new(From, To, "Ahoy", "<p>Ahoy</p>", "Ahoy", "key-1", ReplyTo);

    private async Task<bool> SendAsync(EmailMessage message)
    {
        using var http = new HttpClient(capture, disposeHandler: false) { BaseAddress = ResendEmailSender.BaseAddress };
        var options = Options.Create(new NotificationOptions { ResendApiKey = "re_test" });
        var sender = new ResendEmailSender(http, options, NullLogger<ResendEmailSender>.Instance);

        return await sender.SendAsync(message, TestContext.Current.CancellationToken);
    }

    private sealed class Capture : HttpMessageHandler
    {
        public JsonElement Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var json = await request.Content!.ReadAsStringAsync(cancellationToken);
            Body = JsonElement.Parse(json);

            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace RYAP.Web.Notifications;

/// <summary>
/// Sends through Resend's HTTP API. DigitalOcean blocks outgoing SMTP from droplets, so
/// email has to go over HTTPS.
/// </summary>
internal sealed partial class ResendEmailSender(
    HttpClient http,
    IOptions<NotificationOptions> options,
    ILogger<ResendEmailSender> logger) : IEmailSender
{
    public static readonly Uri BaseAddress = new("https://api.resend.com/");

    public async Task<bool> SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        using var request = new HttpRequestMessage(HttpMethod.Post, "emails")
        {
            Content = JsonContent.Create(new ResendEmail(
                message.From, [message.To], message.Subject, message.Html, message.Text, message.ReplyTo,
                message.Images is { Count: > 0 } images
                    ? [.. images.Select(i => new ResendAttachment(Convert.ToBase64String(i.Content), i.FileName, i.ContentType, i.ContentId))]
                    : null))
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.Value.ResendApiKey);

        // Retries by the resilience handler then can't send the same email twice.
        request.Headers.Add("Idempotency-Key", message.IdempotencyKey);

        using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);

        if (response.IsSuccessStatusCode)
            return true;

        LogRefused(logger, (int)response.StatusCode,
            await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));

        return false;
    }

    private sealed record ResendEmail(
        string From, string[] To, string Subject, string Html, string Text,
        [property: JsonPropertyName("reply_to"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ReplyTo,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ResendAttachment[]? Attachments);

    /// <summary>An inline picture: the HTML shows it as <c>cid:</c> its content ID.</summary>
    private sealed record ResendAttachment(
        string Content,
        string Filename,
        [property: JsonPropertyName("content_type")] string ContentType,
        [property: JsonPropertyName("content_id")] string ContentId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Resend refused an email with status {StatusCode}: {Body}")]
    private static partial void LogRefused(ILogger logger, int statusCode, string body);
}

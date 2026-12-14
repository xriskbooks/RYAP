namespace RYAP.Web.Notifications;

/// <summary>One email, ready to send: a plain-text part, an HTML part, and the pictures the HTML shows.</summary>
internal sealed record EmailMessage(
    string From,
    string To,
    string Subject,
    string Html,
    string Text,
    string IdempotencyKey,
    string? ReplyTo = null,
    IReadOnlyList<InlineImage>? Images = null);

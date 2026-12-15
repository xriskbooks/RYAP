using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Caching.Memory;
using RYAP.Core;

namespace RYAP.Web.Sharing;

/// <summary>
/// The pictures links show in chats and feeds: one per approved joke, and one for the site. Each
/// is painted once and kept in memory; its address changes when its setup does
/// (<see cref="JokeCards.Picture"/>), so browsers and crawlers may keep it a long while.
/// </summary>
internal static class CardEndpoints
{
    private const string Jpeg = "image/jpeg";

    private static readonly TimeSpan KeepFor = TimeSpan.FromHours(12);

    public static IEndpointRouteBuilder MapCardEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/og/jokes/{jokeId:int}.jpg", JokePictureAsync).ExcludeFromDescription();
        app.MapGet("/" + JokeCards.SitePicture, SitePicture).ExcludeFromDescription();

        return app;
    }

    private static async Task<Results<FileContentHttpResult, NotFound>> JokePictureAsync(
        int jokeId, IJokeRepository jokes, CardCache cache, HttpContext context, CancellationToken cancellationToken)
    {
        if (await jokes.FindAsync(jokeId, cancellationToken) is not { Status: JokeStatus.Approved } joke)
            return TypedResults.NotFound();

        var picture = cache.Pictures.GetOrCreate(("joke-card", jokeId, joke.Question), entry =>
        {
            entry.SlidingExpiration = KeepFor;
            entry.Size = 1;
            return JokeCardPainter.Paint(joke.Question);
        })!;

        KeepAWhile(context);
        return TypedResults.File(picture, Jpeg);
    }

    private static FileContentHttpResult SitePicture(CardCache cache, HttpContext context)
    {
        var picture = cache.Pictures.GetOrCreate("site-card", entry =>
        {
            entry.Size = 1;
            return JokeCardPainter.Paint(JokeCards.SiteQuestion);
        })!;

        KeepAWhile(context);
        return TypedResults.File(picture, Jpeg);
    }

    private static void KeepAWhile(HttpContext context) =>
        context.Response.Headers.CacheControl = "public, max-age=86400";
}

/// <summary>
/// The painted pictures, in a cache of their own so its size limit binds nothing else. Each
/// counts 1; a picture is about 60 KB, so a full cache is about 30 MB.
/// </summary>
internal sealed class CardCache : IDisposable
{
    public MemoryCache Pictures { get; } = new(new MemoryCacheOptions { SizeLimit = 500 });

    public void Dispose() => Pictures.Dispose();
}

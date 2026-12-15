using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RYAP.Core;

namespace RYAP.IntegrationTests;

public sealed class SharingTests : IAsyncLifetime
{
    private const string Jpeg = "image/jpeg";

    private readonly RyapFactory factory = new();
    private HttpClient client = null!;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        client = factory.CreateClient();
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        client.Dispose();
        await factory.DisposeAsync();
    }

    [Fact]
    public async Task JokePage_OpensTheDeckAtThatJokeWithItsLinkPreview()
    {
        var jokes = await AllJokesAsync();
        var joke = jokes[^1];

        var html = WebUtility.HtmlDecode(await client.GetStringAsync("/" + JokeCards.Page(joke.Id), Token));

        html.ShouldContain($"<title>{joke.Question} - R-You A Pirate</title>");
        html.ShouldContain($"<meta property=\"og:title\" content=\"{joke.Question}\"");
        html.ShouldContain($"/{JokeCards.Picture(joke.Id, joke.Question)}\"");
        html.ShouldContain($"/{JokeCards.Page(joke.Id)}\"");
        html.ShouldNotContain(joke.Answer);
        html.ShouldContain($"/ {Paths.SeededJokeCount}");
    }

    [Fact]
    public async Task HomePage_PreviewsWithTheSitePicture()
    {
        var html = await client.GetStringAsync("/", Token);

        html.ShouldContain($"/{JokeCards.SitePicture}\"");
        html.ShouldContain("summary_large_image");
    }

    [Fact]
    public async Task JokePicture_IsAJpegForAnApprovedJoke()
    {
        var joke = (await AllJokesAsync())[0];

        using var response = await client.GetAsync("/" + JokeCards.Picture(joke.Id, joke.Question), Token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe(Jpeg);
        response.Headers.CacheControl?.Public.ShouldBeTrue();
        (await response.Content.ReadAsByteArrayAsync(Token)).Length.ShouldBeGreaterThan(1000);
    }

    [Fact]
    public async Task SitePicture_IsAJpeg()
    {
        using var response = await client.GetAsync("/" + JokeCards.SitePicture, Token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe(Jpeg);
    }

    [Fact]
    public async Task JokePicture_IsNotFoundForANoSuchJoke()
    {
        using var response = await client.GetAsync("/og/jokes/99999.jpg", Token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task JokePicture_IsNotFoundForAJokeNotYetOnTheSite()
    {
        var repository = factory.Services.GetRequiredService<IJokeRepository>();
        var receipt = await repository.SubmitAsync(new Contribution
        {
            Email = "anne.bonny@example.com",
            Name = "Anne Bonny",
            Location = "Nassau, Bahamas",
            Question = "What's a pirate's favourite secret?",
            Answer = "One that's buried!"
        }, DateTime.UtcNow, Token);

        using var response = await client.GetAsync($"/og/jokes/{receipt.JokeId}.jpg", Token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private async Task<List<Joke>> AllJokesAsync() =>
        (await client.GetFromJsonAsync<List<Joke>>(Paths.Jokes, Token)).ShouldNotBeNull();
}

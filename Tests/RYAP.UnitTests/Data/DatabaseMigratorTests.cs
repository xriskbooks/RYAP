using RYAP.Core;
using RYAP.Data;

namespace RYAP.UnitTests.Data;

public sealed class DatabaseMigratorTests
{
    private const int MinSimulatedVotes = 3;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task MigrateAsync_IsSafeToRunAgain()
    {
        await using var database = await TestDatabase.CreateAsync(Token);

        await database.CreateMigrator(TestClock.Default).MigrateAsync(Token);

        var jokes = await new SqliteJokeRepository(database.Connections).GetApprovedAsync(Token);
        jokes.Count.ShouldBe(Contributions.SeededJokeCount);
        Directory.GetFiles(database.Directory, "*.bak-*").ShouldBeEmpty();
    }

    [Fact]
    public async Task MigrateAsync_BacksUpAnExistingDatabaseBeforeApplyingScripts()
    {
        await using var database = await TestDatabase.CreateAsync(Token);
        await ForgetLastScriptAsync(database);

        await database.CreateMigrator(TestClock.Default).MigrateAsync(Token);

        var backup = Directory.GetFiles(database.Directory, "*.bak-*").ShouldHaveSingleItem();
        Path.GetFileName(backup).ShouldBe("ryap.db.bak-20261209T153000Z");
    }

    [Fact]
    public async Task MigrateAsync_SeedsSimulatedRatingsForEveryApprovedJoke()
    {
        await using var database = await TestDatabase.CreateAsync(Token, keepSimulatedRatings: true);

        var jokes = await new SqliteJokeRepository(database.Connections).GetApprovedAsync(Token);

        jokes.ShouldAllBe(j => j.Rating.Count >= MinSimulatedVotes);
        jokes.ShouldAllBe(j => j.Rating.Average >= 1 && j.Rating.Average <= RatingRules.MaxStars);
        jokes.Select(j => RatingRules.Band(j.Rating.Average)).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
        (await ScalarAsync(database, "SELECT COUNT(*) FROM Ratings WHERE VoterId NOT LIKE 'sim-%'")).ShouldBe(0);
        (await ScalarAsync(database, "SELECT COUNT(*) FROM Ratings WHERE Stars NOT BETWEEN 1 AND 5")).ShouldBe(0);
    }

    [Fact]
    public async Task MigrateAsync_GivesAVisitorsApprovedJokeSimulatedRatingsToo()
    {
        await using var database = await TestDatabase.CreateAsync(Token);
        var repository = new SqliteJokeRepository(database.Connections);
        var receipt = await repository.SubmitAsync(Contributions.Valid(), TestClock.DefaultNow.UtcDateTime, Token);
        await repository.SetStatusAsync(receipt.JokeId.ShouldNotBeNull(), JokeStatus.Approved, TestClock.DefaultNow.UtcDateTime, Token);
        await database.ExecuteAsync("DELETE FROM SchemaVersions WHERE ScriptName LIKE '%0007_SeedSimulatedRatings.sql'", Token);

        await database.CreateMigrator(TestClock.Default).MigrateAsync(Token);

        var jokes = await repository.GetApprovedAsync(Token);
        jokes.Single(j => j.Id == receipt.JokeId).Rating.Count.ShouldBeGreaterThanOrEqualTo(4);
        jokes.ShouldAllBe(j => j.Rating.Count > 0);
    }

    private static async Task<long> ScalarAsync(TestDatabase database, string sql)
    {
        await using var connection = await database.Connections.OpenAsync(Token);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return (long)(await command.ExecuteScalarAsync(Token))!;
    }

    // Makes DbUp think the seed script is new; re-running it then fails on the
    // existing rows, which is fine here: only the backup taken first matters.
    private static async Task ForgetLastScriptAsync(TestDatabase database)
    {
        await using var connection = await database.Connections.OpenAsync(Token);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM SchemaVersions WHERE ScriptName LIKE '%0002_SeedJokes.sql'";
        (await command.ExecuteNonQueryAsync(Token)).ShouldBe(1);

        await using var wipe = connection.CreateCommand();
        wipe.CommandText = "DELETE FROM Jokes; DELETE FROM Authors;";
        await wipe.ExecuteNonQueryAsync(Token);
    }
}

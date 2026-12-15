using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using RYAP.Data;

namespace RYAP.UnitTests;

/// <summary>A migrated, seeded SQLite file in a temp folder of its own.</summary>
internal sealed class TestDatabase : IAsyncDisposable
{
    private TestDatabase(string directory)
    {
        Directory = directory;
        Path = System.IO.Path.Combine(directory, "ryap.db");
        Connections = new SqliteConnectionFactory($"Data Source={Path}");
    }

    public string Directory { get; }

    public string Path { get; }

    public SqliteConnectionFactory Connections { get; }

    /// <summary>
    /// A fresh database. The simulated ratings the scripts seed are taken out unless asked for,
    /// so a test's own votes are the only ones.
    /// </summary>
    public static async Task<TestDatabase> CreateAsync(CancellationToken cancellationToken, bool keepSimulatedRatings = false)
    {
        var directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ryap-tests", Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(directory);

        var database = new TestDatabase(directory);
        await database.CreateMigrator(TestClock.Default).MigrateAsync(cancellationToken);

        if (!keepSimulatedRatings)
            await database.ExecuteAsync("DELETE FROM Ratings WHERE VoterId LIKE 'sim-%'", cancellationToken);

        return database;
    }

    public async Task ExecuteAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = await Connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public DatabaseMigrator CreateMigrator(TimeProvider clock) =>
        new(Connections, NullLogger<DatabaseMigrator>.Instance, clock);

    public ValueTask DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        System.IO.Directory.Delete(Directory, recursive: true);

        return ValueTask.CompletedTask;
    }
}

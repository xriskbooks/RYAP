using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Hosting;

namespace RYAP.IntegrationTests;

/// <summary>
/// The real app over a fresh SQLite file of its own. The simulated ratings the database
/// scripts seed are taken out once it's up, so a test's own votes are the only ones.
/// </summary>
public sealed class RyapFactory(int contributionPermitLimit = 100, Action<IWebHostBuilder>? configure = null)
    : WebApplicationFactory<Program>
{
    private readonly string directory =
        Path.Combine(Path.GetTempPath(), "ryap-it", Guid.NewGuid().ToString("N"));

    private string DatabasePath => Path.Combine(directory, "ryap.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:ryap", $"Data Source={DatabasePath}");
        builder.UseSetting("Contributions:PermitLimit", contributionPermitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
        configure?.Invoke(builder);
    }

    // The app migrates the database while starting, so by now the scripts have all run.
    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var connection = new SqliteConnection($"Data Source={DatabasePath}");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Ratings WHERE VoterId LIKE 'sim-%'";
        command.ExecuteNonQuery();

        return host;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();

        SqliteConnection.ClearAllPools();

        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }
}

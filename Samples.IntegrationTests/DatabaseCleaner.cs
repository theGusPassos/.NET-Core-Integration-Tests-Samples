using Npgsql;
using Respawn;

namespace Samples.IntegrationTests;

public abstract class DatabaseCleaner : IAsyncLifetime
{
    static Respawner? respawner;
    static string? connectionString;

    public static async Task CreateDatabaseRespawnPoint(string connectionString)
    {
        if (respawner is not null)
        {
            return;
        }

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        DatabaseCleaner.connectionString = builder.ConnectionString;

        using var connection = new NpgsqlConnection(DatabaseCleaner.connectionString);
        await connection.OpenAsync();
        respawner = await Respawner.CreateAsync(connection, new()
        {
            TablesToIgnore =
            [
                "__EFMigrationsHistory",
            ],
            DbAdapter = DbAdapter.Postgres,
        });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await respawner!.ResetAsync(connection);
    }

    public Task InitializeAsync() => Task.CompletedTask;
}


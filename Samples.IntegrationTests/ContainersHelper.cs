using Testcontainers.PostgreSql;

namespace Samples.IntegrationTests;

public static class ContainersHelper
{
    public static readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:latest")
        .WithDatabase(PostgreSqlBuilder.DefaultDatabase)
        .WithUsername(PostgreSqlBuilder.DefaultUsername)
        .WithPassword(PostgreSqlBuilder.DefaultPassword)
        .WithPortBinding(15432, PostgreSqlBuilder.PostgreSqlPort)
        .Build();

    public static Task StartPostgresContainer() => dbContainer.StartAsync();

    public static async Task StopPostgresContainer()
    {
        await dbContainer.StopAsync();
        await dbContainer.DisposeAsync();
    }
}


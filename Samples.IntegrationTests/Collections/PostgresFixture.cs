namespace Samples.IntegrationTests.Collections;

// we don't want to start postgres before each test
// this fixture allows us to run and stop it only once
//
// when I have multiple containers for a use case I'll create a
// specific fixture for it to make sure tests are only starting
// what they'll use

public class PostgresFixture : IAsyncLifetime
{
    public Task InitializeAsync() => ContainersHelper.StartPostgresContainer();
    public Task DisposeAsync() => ContainersHelper.StopPostgresContainer();
}

[CollectionDefinition(nameof(PostgresCollection), DisableParallelization = true)]
public class PostgresCollection : ICollectionFixture<PostgresFixture>
{
}


![.NET Core 9](https://img.shields.io/badge/.NET%20Core-9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

# .NET Core Integration Tests Samples

Basic integration test samples for quick reference.

[Post on Microsservices Integration Tests](https://gustavopassos.hashnode.dev/microsservices-integration-tests-in-net-core-grpc)

## Libraries

- [XUnit](https://github.com/xunit/xunit)
- [Testcontainers](https://dotnet.testcontainers.org)
- [Bogus](https://github.com/bchavez/Bogus)
- [Respawn](https://github.com/jbogard/Respawn)
- [Moq](https://github.com/devlooped/moq)

## Run Tests
```
dotnet test
```

## About

### What the samples cover

- http tests
- grpc tests
- tests with containers
- tests with multiple services

### Collections

In XUnit a Collection Fixture will run before and after every test in that collection. In this example its a `PostgresFixture` that starts the postgres container.

I'm doing this to use the same container instead of starting one container _per test_. With this approach our tests share the same database, this means I can't run tests in parallel - hence `DisableParallelization` - and the DB must be clean before each test - more on that later.

```
public class PostgresFixture : IAsyncLifetime
{
    public Task InitializeAsync() => ContainersHelper.StartPostgresContainer();
    public Task DisposeAsync() => ContainersHelper.StopPostgresContainer();
}

[CollectionDefinition(nameof(PostgresCollection), DisableParallelization = true)]
public class PostgresCollection : ICollectionFixture<PostgresFixture>
{
}
```

### WebApplicationFactories

The sample factory overrides the DB connection string and run DB migrations. After the first migration I'm creating the Respawn checkpoint, this lib will keep track of DB changes after this checkpoint so we can reset later. This is more performatic than stopping, starting the container and running migrations again.

```
builder.ConfigureTestServices(async services =>
{
    var serviceProvider = services.BuildServiceProvider();
    using var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
    await DatabaseCleaner.CreateDatabaseRespawnPoint(ContainersHelper.dbContainer.GetConnectionString());
});
```

The other factory is more complicated, it depends on the Sample Service. The connection is through gRPC so I'm mocking the `CreateClient` to return the in-memory client was created for that test.

### Database Cleaner

Every test that uses the DB must extend `DatabaseCleaner` so the database is restored to its initial checkpoint after each test.

## License

This is free and unencumbered software released into the public domain.
For more information, please refer to http://unlicense.org


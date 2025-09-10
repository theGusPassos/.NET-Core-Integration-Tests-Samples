using Bogus;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Samples.Db;
using Samples.IntegrationTests.Collections;
using Samples.IntegrationTests.Factories;
using Samples.Models;

namespace Samples.IntegrationTests.Web;

[Collection(nameof(PostgresCollection))]
public class MultipleServicesTests : DatabaseCleaner
{
    static GrpcChannel CreateGrpcChannel(HttpClient client)
        => GrpcChannel.ForAddress("http://localhost",
            new GrpcChannelOptions
            {
                HttpClient = client,
            });

    [Fact]
    public async Task GetTenantWithUsersAsync_ShouldReturnExistingUserAndTenantName()
    {
        var sampleAppFactory = new SampleAppFactory();
        var sampleAppClient = sampleAppFactory.CreateClient();

        var anotherAppFactory = new AnotherServiceAppFactory();
        anotherAppFactory.GrpcClients.Add(
            nameof(UserService.UserServiceClient),
            new (typeof(UserService.UserServiceClient), sampleAppClient));

        var client = new TenantService.TenantServiceClient(CreateGrpcChannel(anotherAppFactory.CreateClient()));

        var faker = new Faker();
        var userInDb = new User
        {
            Id = Guid.NewGuid(),
            Name = faker.Random.Word(),
            Email = faker.Random.Word(),
        };

        using var scope = sampleAppFactory.Services.CreateScope();
        using var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Users.AddAsync(userInDb);
        await db.SaveChangesAsync();

        var response = await client.GetTenantWithUsersAsync(new ());

        Assert.Equal("Default", response.TenantName);
        Assert.Contains(new UserProto {
            Id = userInDb.Id.ToString(),
            Name = userInDb.Name,
            Email= userInDb.Email,
        }, response.Users);
    }
}


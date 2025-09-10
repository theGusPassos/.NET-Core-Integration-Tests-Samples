using Bogus;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Samples.Db;
using Samples.IntegrationTests.Collections;
using Samples.IntegrationTests.Factories;
using Samples.Models;

namespace Samples.IntegrationTests.Web;

[Collection(nameof(PostgresCollection))]
public class SimpleGrpcTests : DatabaseCleaner
{
    static GrpcChannel CreateGrpcChannel(HttpClient client)
        => GrpcChannel.ForAddress("http://localhost",
            new GrpcChannelOptions
            {
                HttpClient = client,
            });

    [Fact]
    public async Task GetUser_ShouldReturnExistingUser()
    {
        var sampleAppFactory = new SampleAppFactory();
        var client = new UserService.UserServiceClient(CreateGrpcChannel(sampleAppFactory.CreateClient()));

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

        var response = await client.GetUserAsync(new GetUserRequest { UserId = userInDb.Id.ToString() });
        Assert.Equivalent(userInDb, new User
        {
            Id = Guid.Parse(response.User.Id),
            Email = response.User.Email,
            Name = response.User.Name,
        });
    }

    [Fact]
    public async Task GetUsers_ShouldReturnEmpty()
    {
        var sampleAppFactory = new SampleAppFactory();
        var client = new UserService.UserServiceClient(CreateGrpcChannel(sampleAppFactory.CreateClient()));
        var response = await client.GetUsersAsync(new());
        Assert.Empty(response.Users);
    }
}


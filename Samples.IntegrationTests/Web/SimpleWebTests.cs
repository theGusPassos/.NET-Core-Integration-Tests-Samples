using System.Net.Http.Json;
using Bogus;
using Microsoft.Extensions.DependencyInjection;
using Samples.Db;
using Samples.IntegrationTests.Collections;
using Samples.IntegrationTests.Factories;
using Samples.Models;

namespace Samples.IntegrationTests.Web;

[Collection(nameof(PostgresCollection))]
public class SimpleWebTests : DatabaseCleaner
{
    [Fact]
    public async Task GetUser_ShouldReturnExistingUser()
    {
        var sampleAppFactory = new SampleAppFactory();
        var client = sampleAppFactory.CreateClient();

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

        var result = await client.GetAsync($"/users/{userInDb.Id}");
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<User>();
        Assert.Equivalent(userInDb, response);
    }

    [Fact]
    public async Task GetUsers_ShouldReturnEmpty()
    {
        var sampleAppFactory = new SampleAppFactory();
        var client = sampleAppFactory.CreateClient();

        var result = await client.GetAsync($"/users");
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<User[]>();
        Assert.Empty(response!);
    }
}


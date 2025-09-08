using System.Net.Http.Json;
using Bogus;
using Microsoft.Extensions.DependencyInjection;
using Samples.Db;
using Samples.Models;

namespace Samples.IntegrationTests.Web;

public class WebTests
{
    [Fact]
    public async Task GetUser_ShouldReturnExistingUser()
    {
        await ContainersHelper.StartPostgresContainer();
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

        await ContainersHelper.StopPostgresContainer();
    }
}


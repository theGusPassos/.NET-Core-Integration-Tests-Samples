using System.Net.Http.Json;
using Bogus;
using Samples.Models;

namespace Samples.IntegrationTests.Web;

public class WebTests
{
    [Fact]
    public async Task GetUser_ShouldReturnExistingUser()
    {
        await ContainersHelper.StartPostgresContainer();
        var client = new SampleAppFactory().CreateClient();

        var faker = new Faker();
        var userInDb = new User
        {
            Id = Guid.NewGuid(),
            Name = faker.Random.Word(),
            Email = faker.Random.Word(),
        };

        var result = await client.GetAsync($"/users/{userInDb.Id}");
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<User>();
        Assert.Equal(userInDb, response);

        await ContainersHelper.StopPostgresContainer();
    }
}


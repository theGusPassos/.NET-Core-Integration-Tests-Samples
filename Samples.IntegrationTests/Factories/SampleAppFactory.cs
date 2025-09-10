using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Samples.Db;

namespace Samples.IntegrationTests.Factories;

public class SampleAppFactory : WebApplicationFactory<SampleProgram>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config)
            => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = ContainersHelper.dbContainer.GetConnectionString(),
            }));

        builder.ConfigureTestServices(async services =>
        {
            var serviceProvider = services.BuildServiceProvider();
            using var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
            dbContext.Database.Migrate();
            await DatabaseCleaner.CreateDatabaseRespawnPoint(ContainersHelper.dbContainer.GetConnectionString());
        });
    }
}


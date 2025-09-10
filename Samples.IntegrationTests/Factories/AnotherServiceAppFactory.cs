using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.ClientFactory;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Samples.IntegrationTests.Factories;

public class AnotherServiceAppFactory : WebApplicationFactory<AnotherProgram>
{
    public Dictionary<string, (Type, HttpClient)> GrpcClients { get; set; } = [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            RemoveAllGrpcClients(services);
            services.AddSingleton(s =>
            {
                var mock = new Mock<GrpcClientFactory>();
                foreach (var (grpcName, (type, client)) in GrpcClients)
                {
                    mock.Setup(f => f.CreateClient<It.IsAnyType>(grpcName))
                        .Returns((string name) => {
                            if (GrpcClients.TryGetValue(name, out var value))
                            {
                                return Activator.CreateInstance(value.Item1, GrpcChannel.ForAddress(value.Item2.BaseAddress!,
                                    new GrpcChannelOptions
                                    {
                                        HttpClient = value.Item2,
                                    }))!;
                            }
                            return null;
                        });
                }
                return mock.Object;
            });
        });

        return;
    }

    static void RemoveAllGrpcClients(IServiceCollection services)
    {
        var grpcClientRegistrations = services
            .Where(service => service.ServiceType.IsAssignableTo(typeof(ClientBase)))
            .ToList();
        foreach (var grpcClientRegistration in grpcClientRegistrations)
        {
            services.Remove(grpcClientRegistration);
        }
    }
}


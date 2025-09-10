using Grpc.Core;
using Grpc.Net.ClientFactory;

namespace Samples.AnotherService.Grpc;

public class TenantGrpcService(GrpcClientFactory grpcClientFactory) : TenantService.TenantServiceBase
{
    readonly GrpcClientFactory grpcClientFactory = grpcClientFactory;

    public override async Task<GetTenantWithUsersResponse> GetTenantWithUsers(GetTenantWithUsersRequest request, ServerCallContext _)
    {
        var userClient = grpcClientFactory.CreateClient<UserService.UserServiceClient>(nameof(UserService.UserServiceClient));
        var usersResponse = await userClient.GetUsersAsync(new ());
        var response = new GetTenantWithUsersResponse { TenantName = "Default" };
        response.Users.AddRange(usersResponse.Users);
        return response;
    }
}


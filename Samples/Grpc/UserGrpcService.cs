using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Samples.Db;

namespace Samples.Grpc;

public class UserGrpcService(ApplicationDbContext dbContext) : UserService.UserServiceBase
{
    readonly ApplicationDbContext dbContext = dbContext;

    public override async Task<GetUsersResponse> GetUsers(GetUsersRequest request, ServerCallContext _)
    {
        var users = await dbContext.Users.ToListAsync();
        var response = new GetUsersResponse();
        response.Users.AddRange(users.Select(u => new UserProto
        {
            Id = u.Id.ToString(),
            Name = u.Name,
            Email = u.Email,
        }));
        return response;
    }

    public override async Task<GetUserResponse> GetUser(GetUserRequest request, ServerCallContext _)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == Guid.Parse(request.UserId));
        var response = new GetUserResponse
        {
            User = user is not null
                ? new UserProto
                {
                    Id = user.Id.ToString(),
                    Name = user.Name,
                    Email = user.Email,
                }
                : null,
        };
        return response;
    }
}


using Samples.AnotherService.Grpc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();
builder.Services.AddGrpcClient<UserService.UserServiceClient>(nameof(UserService.UserServiceClient), o =>
{
    // skipping config in this example since it will
    // be overriden by test test mock
});

var app = builder.Build();
app.MapGrpcService<TenantGrpcService>();


app.Run();

public partial class AnotherProgram { }


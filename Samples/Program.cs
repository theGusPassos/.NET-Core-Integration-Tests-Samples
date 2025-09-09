using Microsoft.EntityFrameworkCore;
using Samples.Db;
using Samples.Grpc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(c => c.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddGrpc();

var app = builder.Build();
app.MapControllers();
app.MapGrpcService<UserGrpcService>();
app.Run();

public partial class SampleProgram { }


using Microsoft.EntityFrameworkCore;
using Samples.Db;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(c => c.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
app.MapControllers();
app.Run();

public partial class SampleProgram { }


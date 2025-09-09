using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samples.Db;
using Samples.Models;

namespace Samples.Web;

[Route("/users")]
[ApiController]
public class UserController(ApplicationDbContext dbContext) : ControllerBase
{
    readonly ApplicationDbContext dbContext = dbContext;

    [HttpGet]
    public async Task<ActionResult<User>> GetUsers()
    {
        var users = await dbContext.Users.ToListAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(string id)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == Guid.Parse(id));
        if (user != null)
        {
            return Ok(user);
        }

        return NotFound();
    }
}


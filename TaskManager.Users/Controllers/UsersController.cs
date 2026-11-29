using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Users.Data;
using TaskManager.Users.Models;

namespace TaskManager.Users.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(UsersDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserItem>>> GetAll(CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking().ToListAsync(cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserItem>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserItem>> Create(UserItem user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }
}

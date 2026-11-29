using Microsoft.EntityFrameworkCore;
using TaskManager.Users.Models;

namespace TaskManager.Users.Data;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    public DbSet<UserItem> Users => Set<UserItem>();
}

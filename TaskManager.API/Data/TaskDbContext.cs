using Microsoft.EntityFrameworkCore;

namespace TaskManager.API.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }
        public DbSet<Models.TaskItem> Tasks { get; set; } = null!;
    }
}

using Microsoft.EntityFrameworkCore;
using TaskManager.Devices.Models;

namespace TaskManager.Devices.Data;

public sealed class DevicesDbContext(DbContextOptions<DevicesDbContext> options) : DbContext(options)
{
    public DbSet<DeviceItem> Devices => Set<DeviceItem>();
}

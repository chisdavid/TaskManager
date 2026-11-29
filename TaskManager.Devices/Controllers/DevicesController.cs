using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Devices.Data;
using TaskManager.Devices.Models;

namespace TaskManager.Devices.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DevicesController(DevicesDbContext db, IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DeviceItem>>> GetAll(CancellationToken cancellationToken)
    {
        return await db.Devices.AsNoTracking().ToListAsync(cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DeviceItem>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var device = await db.Devices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return device is null ? NotFound() : Ok(device);
    }

    [HttpPost]
    public async Task<ActionResult<DeviceItem>> Create(DeviceItem device, CancellationToken cancellationToken)
    {
        var usersClient = httpClientFactory.CreateClient("users");
        using var response = await usersClient.GetAsync($"api/users/{device.UserId}", cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return UnprocessableEntity(new { message = $"User '{device.UserId}' does not exist." });
        }

        response.EnsureSuccessStatusCode();

        db.Devices.Add(device);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = device.Id }, device);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DeviceItem>> Update(Guid id, DeviceItem updatedDevice, CancellationToken cancellationToken)
    {
        var device = await db.Devices.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (device is null)
        {
            return NotFound();
        }

        var usersClient = httpClientFactory.CreateClient("users");
        using var response = await usersClient.GetAsync($"api/users/{updatedDevice.UserId}", cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return UnprocessableEntity(new { message = $"User '{updatedDevice.UserId}' does not exist." });
        }

        response.EnsureSuccessStatusCode();

        device.Name = updatedDevice.Name;
        device.UserId = updatedDevice.UserId;
        await db.SaveChangesAsync(cancellationToken);

        return Ok(device);
    }
}

namespace TaskManager.Devices.Models;

public sealed class DeviceItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public Guid UserId { get; set; }
}

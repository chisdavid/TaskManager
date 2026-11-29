using Microsoft.EntityFrameworkCore;
using TaskManager.Devices.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DevicesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("devicesdb")));
builder.Services.AddHttpClient("users", client =>
    client.BaseAddress = new Uri("http://users"));

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<DevicesDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapControllers();

app.Run();

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgress")
    .WithDataVolume()
    .WithRepl();
var taskDatabase = postgres.AddDatabase("taskmanager");
var usersDatabase = postgres.AddDatabase("usersdb");
var devicesDatabase = postgres.AddDatabase("devicesdb");

builder.AddProject<Projects.TaskManager_API>("api")
    .WithReference(taskDatabase)
    .WaitFor(taskDatabase)
    .WithExternalHttpEndpoints();

var users = builder.AddProject<Projects.TaskManager_Users>("users")
    .WithReference(usersDatabase)
    .WaitFor(usersDatabase)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.TaskManager_Devices>("devices")
    .WithReference(devicesDatabase)
    .WithReference(users)
    .WaitFor(devicesDatabase)
    .WaitFor(users)
    .WithExternalHttpEndpoints();

builder.Build().Run();

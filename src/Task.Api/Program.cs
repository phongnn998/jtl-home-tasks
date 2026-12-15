using FastEndpoints;
using Task.Users.DependencyInjection;
using Task.WorkItems.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUsersModule();
builder.Services.AddWorkItemsModule();
builder.Services.AddFastEndpoints(options =>
{
    options.DisableAutoDiscovery = true;
    options.Assemblies =
    [
        typeof(UsersModule).Assembly,
        typeof(WorkItemsModule).Assembly
    ];
});

var app = builder.Build();

app.UseFastEndpoints();
app.Run();

public partial class Program;

using Microsoft.Extensions.DependencyInjection;

//var services = new ServiceCollection();
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IWorkItemService, WorkItemService>();
//services.AddSingleton<ConsoleMenu>();
builder.Services.AddSingleton<IWorkItemRepositories,
                      InMemoryWorkItemRepositories>();

// services.AddSingleton<IWorkItemService,
//                       WorkItemService>();

// services.AddSingleton<ConsoleMenu>();

// using var provider = services.BuildServiceProvider(
//     new ServiceProviderOptions
//     {
//         ValidateScopes = true,
//         ValidateOnBuild = true
//     }
// );

// var menu = provider.GetRequiredService<ConsoleMenu>();

// menu.Run();
var app = builder.Build();
app.MapControllers();
app.Run();

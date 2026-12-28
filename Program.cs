using System;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;


var services = new ServiceCollection();
services.AddSingleton<IWorkItemService,WorkItemService>();
services.AddSingleton<ConsoleMenu,ConsoleMenu>();
services.AddScoped<IWorkItemService, WorkItemService>();

using var provider = services.BuildServiceProvider(
    new ServiceProviderOptions
    {
        ValidateScopes = true
    }
);
using var scope1 = provider.CreateScope();
using var scope2 = provider.CreateScope();


var service1 = scope1.ServiceProvider.GetRequiredService<IWorkItemService>();

var service2 = scope2.ServiceProvider.GetRequiredService<IWorkItemService>();

Console.WriteLine(object.ReferenceEquals(service1, service2));

//IWorkItemService service = new WorkItemService();



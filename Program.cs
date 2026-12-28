using System;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;


var services = new ServiceCollection();
services.AddSingleton<IWorkItemService,WorkItemService>();
services.AddSingleton<ConsoleMenu,ConsoleMenu>();
using var provider=services.BuildServiceProvider();
var obj = provider.GetRequiredService<ConsoleMenu>();   


//IWorkItemService service = new WorkItemService();


obj.Run();

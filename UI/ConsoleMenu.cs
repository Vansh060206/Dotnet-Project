using System;
public class ConsoleMenu
{
    private readonly IWorkItemService _service;
    public ConsoleMenu(IWorkItemService service)
    {
        _service=service;
    }
    public void Run()
    {
        while (true)
{
    Console.WriteLine("\n===== FLOWDESK =====");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. Display Tasks");
    Console.WriteLine("3. Complete Task");
    Console.WriteLine("4. Delete Task");
    Console.WriteLine("5. Exit");

    Console.Write("Enter your choice: ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid Output");
        continue;
    }
    switch (choice)
    {
        case 1:
            Console.WriteLine("Enter Title");
            string title = Console.ReadLine() ?? "";

            Console.WriteLine("Enter Description");
            string description = Console.ReadLine() ?? "";

            WorkItem task = new WorkItem
            {
                Title = title,
                Description = description

            };
            _service.AddTask(task);
            break;

                case 2:
                    {
                        var tasks = _service.GetAllTasks();

                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("No tasks available");
                            break;
                        }

                        foreach (WorkItem item in tasks)
                        {
                            Console.WriteLine($"ID: {item.Id}");
                            Console.WriteLine($"Title: {item.Title}");
                            Console.WriteLine($"Description: {item.Description}");
                            Console.WriteLine($"Completed: {item.IsCompleted}");
                            Console.WriteLine($"Created At: {item.CreatedAt}");
                        }

                        break;
                    }

                case 3:
                    {
                Console.Write("Enter Task ID: ");

                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    _service.CompleteTask(id);
                }
                else
                {
                    Console.WriteLine("Invalid ID");
                }
                break;
            }
        case 4:
            {
                Console.Write("Enter Task ID: ");

                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    _service.DeleteTask(id);
                }
                else
                {
                    Console.WriteLine("Invalid ID");
                }

                break;
            }
        case 5:
            return;

        default:
            Console.WriteLine("invalid choice");
            break;
    }

}

    }
    
} 

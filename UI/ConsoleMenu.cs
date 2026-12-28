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
            Console.WriteLine("DEBUG: Case 2 entered");
            _service.DisplayTask();
            Console.WriteLine("DEBUG: Case 2 finished");

            break;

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

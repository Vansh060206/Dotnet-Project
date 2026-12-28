using System;
using System.Reflection.Metadata;

class WorkItemService : IWorkItemService
{
    private readonly List<WorkItem> tasks = new List<WorkItem>();
    private int nxtid = 1;
    public void AddTask(WorkItem Task)
    {

        if (string.IsNullOrWhiteSpace(Task.Title))
        {
            Console.WriteLine("Enter title");
        }
        Task.Id = nxtid;
        nxtid++;
        tasks.Add(Task);
        Console.WriteLine("Task Added");


    }
    public void DisplayTask()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No task Available");
        }
        Console.WriteLine($"Total tasks: {tasks.Count}");
        foreach (WorkItem item in tasks)
        {
            Console.WriteLine($"ID: {item.Id}");
            Console.WriteLine($"Title: {item.Title}");
            Console.WriteLine($"IsCompleted: {item.IsCompleted}");
            Console.WriteLine($"Time: {item.CreatedAt}");
        }
    }
    public void CompleteTask(int Id)
    {
        foreach (WorkItem item in tasks)
        {
            if (item.Id == Id)
            {
                if (item.IsCompleted)
                {
                    Console.WriteLine("Task already completed");

                }
                else
                {
                    item.IsCompleted = true;
                    Console.WriteLine("Task completed succesfully");

                }
                return;

            }

        }
        Console.WriteLine("task not found ");
    }
    public void DeleteTask(int Id)
    {
        foreach (WorkItem item in tasks)
        {
            if (item.Id == Id)
            {
                tasks.Remove(item);
                Console.WriteLine("Task deleted");
                return;
            }

        }
        Console.WriteLine("task not found");
    }


}

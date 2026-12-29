using System;
public interface IWorkItemService
{
    OperationResult AddTask(WorkItem task);

    OperationResult CompleteTask(int id);

    OperationResult DeleteTask(int id);

    IReadOnlyList<WorkItem> GetAllTasks();
}

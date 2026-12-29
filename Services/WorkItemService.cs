using System;
using System.Reflection.Metadata;

class WorkItemService : IWorkItemService
{
    private readonly IWorkItemRepositories _repo;
    public WorkItemService(IWorkItemRepositories repo)
    {
        _repo = repo;
    }
    public OperationResult AddTask(WorkItem Task)
    {

        if (string.IsNullOrWhiteSpace(Task.Title))
        {
            return new OperationResult
            {
                success = false,
                message = "title required"
            };

        }
        _repo.Add(Task);
        return new OperationResult
        {
            success = true,
            message = "task added"
        };


    }
    public IReadOnlyList<WorkItem> GetAllTasks()
    {
        return _repo.GetAll();
    }
    public OperationResult CompleteTask(int Id)
    {
        var task = _repo.GetById(Id);
        if (task == null)
        {
            return new OperationResult
            {
                success = true,
                message = "task not found"
            };
        }
        if (task.IsCompleted)
        {
            return new OperationResult
            {
                success = true,
                message = "task already completed"
            };
        }
        task.IsCompleted = true;
        _repo.Update(task);
        return new OperationResult
        {
            success = true,
            message = "task  completed succesfully"
        };


    }
    public OperationResult DeleteTask(int Id)
    {
        var task = _repo.GetById(Id);
        if (task == null)
        {
            return new OperationResult
            {
                success = true,
                message = "task not found"
            };
        }


        _repo.Delete(task);
        return new OperationResult
        {
            success = true,
            message = "task  deleted succesfully"
        };

    }

}

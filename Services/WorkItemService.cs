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
    public OperationResult UpdateTask(
    int id,
    string title,
    string description)
    {
        var task = _repo.GetById(id);

        if (task == null)
        {
            return new OperationResult
            {
                success = false,
                message = "Task not found"
            };
        }

        if (string.IsNullOrWhiteSpace(title) ||
            title.Length < 3 || title.Length > 100 ||
            description == null || description.Length > 500)
        {
            return new OperationResult
            {
                success = false,
                message = "Invalid title or description"
            };
        }

        task.Title = title;
        task.Description = description;

        _repo.Update(task);

        return new OperationResult
        {
            success = true,
            message = "Task updated successfully"
        };
    }

}

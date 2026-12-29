public class InMemoryWorkItemRepositories : IWorkItemRepositories
{
    private readonly List<WorkItem> _tasks = new();
    private int _nextid = 1;
    public void Add(WorkItem task)
    {
        _tasks.Add(task);
        task.Id = _nextid++;
    }
    public WorkItem? GetById(int id)
{
    return _tasks.Find(t => t.Id == id);
}
    public IReadOnlyList<WorkItem> GetAll()
    {
        return _tasks.AsReadOnly();
    }
 public void Delete(WorkItem task)
{
    _tasks.Remove(task);
}
    public void Update(WorkItem t)
    {
        var task = _tasks.Find(t => t.Id == 1);

        if (task != null)
        {
            task.IsCompleted = true;
        }
    }
}

public interface IWorkItemRepositories
{
    void Add(WorkItem task);
    WorkItem? GetById(int Id);
    IReadOnlyList<WorkItem> GetAll();
    void Update(WorkItem task);
    void Delete(WorkItem task);    
}

using System;
public interface IWorkItemService
{
    public void AddTask(WorkItem Task);
    public void DisplayTask();
    public void CompleteTask(int Id);
    public void DeleteTask(int Id);
    


    
}

using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class WorkItemController : ControllerBase
{
    private readonly IWorkItemService _service;
    public WorkItemController(IWorkItemService service)
    {
        _service = service;
    }
    [HttpGet]
    public IActionResult GetAll()
    {
        var tasks = _service.GetAllTasks();
        return Ok(tasks);
    }
    [HttpPost]
    public IActionResult Add([FromBody] WorkItem task)
    {
        var res = _service.AddTask(task);
        if (!res.success)
        {
            return BadRequest(res.message);

        }
        return Ok(res);
    }
    [HttpPatch("{id:int}/complete")]
    public IActionResult Complete(int id)
    {
        var res = _service.CompleteTask(id);
        if (!res.success)
        {
            return BadRequest(res.message);
        }
        return Ok(res);
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var res = _service.DeleteTask(id);
        if (!res.success)
        {
            return BadRequest(res.message);
        }
        return Ok(res);
        
    }
}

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
    [HttpGet]
    [HttpGet]
    public IActionResult GetAll(
    [FromQuery] string? search = null,
    [FromQuery] bool? isCompleted = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        Console.WriteLine("Controller executed");
        // 1. Validate pagination
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Invalid pagination parameters");
        }

        // 2. Retrieve tasks
        var tasks = _service.GetAllTasks().AsEnumerable();

        // 3. Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            tasks = tasks.Where(t =>
                t.Title.Contains(search,
                    StringComparison.OrdinalIgnoreCase));
        }

        // 4. Filter by status
        if (isCompleted.HasValue)
        {
            tasks = tasks.Where(t =>
                t.IsCompleted == isCompleted.Value);
        }

        // 5. Count and sort
        int totalCount = tasks.Count();

        tasks = tasks.OrderBy(t => t.Id);

        // 6. Pagination
        long offset = (long)(page - 1) * pageSize;

        var items = tasks
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .Select(t => new WorkItemResponseDto
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        IsCompleted = t.IsCompleted,
        CreatedAt = t.CreatedAt
    })
    .ToList();

        // 7. Calculate total pages
        int totalPages = (int)Math.Ceiling(
            (double)totalCount / pageSize
        );

        // 8. Return response
        var response = new PagedResponseDto<WorkItemResponseDto>
        {
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            Items = items
        };

        return Ok(response);
    }
    [HttpPost]
    [HttpPost]
    [HttpPost]
    public IActionResult Add([FromBody] CreateWorkItemDto dto)
    {
        var task = WorkItemMapper.ToEntity(dto);

        var res = _service.AddTask(task);

        if (!res.success)
            return BadRequest(res.message);

        return StatusCode(201, WorkItemMapper.ToDto(task));
    }
    [HttpPatch("{id:int}/complete")]
    public IActionResult Complete(int id)
    {
        var res = _service.CompleteTask(id);
        if (!res.success)
        {
            return ErrorResponseHelper.ToActionResult(
            res,
            HttpContext
        );
        }
        return Ok(res);
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var res = _service.DeleteTask(id);
        if (!res.success)
        {
            return ErrorResponseHelper.ToActionResult(
             res,
             HttpContext
         );
        }
        return Ok(res);

    }
    [HttpPut("{id:int}")]
    public IActionResult Update(
    [FromRoute] int id,
    [FromBody] UpdateWorkItemDto dto)
    {
        var res = _service.UpdateTask(
            id,
            dto.Title,
            dto.Description
        );

        if (!res.success)
        {
            if (res.message == "Task not found")
                return NotFound(res.message);

            return ErrorResponseHelper.ToActionResult(
           res,
           HttpContext
       );
        }

        return Ok(res);
    }
    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        throw new InvalidOperationException(
            "testing global exception handler"
        );
    }
}

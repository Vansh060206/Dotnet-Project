public static class WorkItemMapper
{
    public static WorkItem ToEntity(CreateWorkItemDto dto)
    {
        return new WorkItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static WorkItemResponseDto ToDto(WorkItem task)
    {
        return new WorkItemResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt
        };
    }
}

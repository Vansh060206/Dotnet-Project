using System.ComponentModel.DataAnnotations;

public class CreateWorkItemDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Title must contain 3 to 100 characters")]
    public string Title { get; set; } = "";

    [MaxLength(500,
        ErrorMessage = "Description cannot exceed 500 characters")]
    public string Description { get; set; } = "";
}

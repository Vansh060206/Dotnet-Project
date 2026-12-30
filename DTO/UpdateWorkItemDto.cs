using System.ComponentModel.DataAnnotations;

public class UpdateWorkItemDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [MaxLength(500)]
    public string Description { get; set; } = "";
}

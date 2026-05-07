using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.DTOs.Tasks;

public class UpdateTaskDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public Models.TaskStatus? Status { get; set; }

    public TaskPriority? Priority { get; set; }

    public DateTime? DueDate { get; set; }
}

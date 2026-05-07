namespace TaskManagerAPI.DTOs.Tasks;

public class TaskStatsDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int InProgress { get; set; }
    public int Overdue { get; set; }
    public float CompletionRate { get; set; }
}

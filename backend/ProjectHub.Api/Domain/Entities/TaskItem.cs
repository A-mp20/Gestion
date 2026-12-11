namespace ProjectHub.Api.Domain.Entities;
public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public TaskStatusItem Status { get; set; } = TaskStatusItem.Todo;
    public string? AssignedMemberName { get; set; }
    public double EstimatedHours { get; set; } = 4.0;
    public int CompletionPercentage { get; set; } = 0; // 0 a 100
}
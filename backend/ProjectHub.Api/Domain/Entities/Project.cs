namespace ProjectHub.Api.Domain.Entities;
public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty; // Ej: "PRJ-CORE-01" para integraciones externas
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? TargetEndDate { get; set; }
    public double DailyTeamCapacityHours { get; set; } = 8.0; // Capacidad estimada conjunta del equipo

    public List<ProjectMember> Members { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
    public List<ProjectNote> Notes { get; set; } = new();
    public List<LinkedProject> LinkedProjects { get; set; } = new();
}
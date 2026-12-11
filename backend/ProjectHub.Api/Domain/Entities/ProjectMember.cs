namespace ProjectHub.Api.Domain.Entities;
public class ProjectMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Ej: "Backend .NET", "Frontend Vue", "QA"
    public double DailyHoursAllocation { get; set; } = 4.0;
}
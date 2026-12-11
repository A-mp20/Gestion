using ProjectHub.Api.Application.DTOs;
using ProjectHub.Api.Domain.Entities;

namespace ProjectHub.Api.Application.Services;

public class ProjectMetricsService
{
    public ProjectSummaryDto BuildSummary(Project project)
    {
        var totalHours = project.Tasks.Sum(t => Math.Max(0, t.EstimatedHours));
        var completedWeightedHours = project.Tasks.Sum(t =>
            Math.Max(0, t.EstimatedHours) * (Math.Clamp(t.CompletionPercentage, 0, 100) / 100.0));

        var progress = totalHours > 0
            ? Math.Round((completedWeightedHours / totalHours) * 100, 1)
            : 0;

        var remainingHours = Math.Round(Math.Max(0, totalHours - completedWeightedHours), 1);

        var capacityPerDay = project.Members.Count > 0
            ? project.Members.Sum(m => Math.Max(0.5, m.DailyHoursAllocation))
            : Math.Max(1.0, project.DailyTeamCapacityHours);

        var estimatedDays = remainingHours > 0 ? Math.Ceiling(remainingHours / capacityPerDay) : 0;
        DateTime? estimatedEndDate = remainingHours > 0
            ? DateTime.UtcNow.Date.AddDays(estimatedDays)
            : project.TargetEndDate ?? DateTime.UtcNow.Date;

        return new ProjectSummaryDto(
            project.Id,
            project.Code,
            project.Name,
            project.Status,
            progress,
            remainingHours,
            estimatedEndDate,
            project.Members.Count,
            project.Tasks.Count,
            project.Notes.Count,
            project.LinkedProjects.Count
        );
    }
}
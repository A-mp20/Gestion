using ProjectHub.Api.Domain.Entities;

namespace ProjectHub.Api.Application.DTOs;

public record ProjectSummaryDto(
    Guid Id,
    string Code,
    string Name,
    ProjectStatus Status,
    double ProgressPercentage,
    double RemainingHours,
    DateTime? EstimatedCompletionDate,
    int MembersCount,
    int TasksCount,
    int NotesCount,
    int LinkedProjectsCount
);
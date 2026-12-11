using Microsoft.AspNetCore.Mvc;
using ProjectHub.Api.Application.Services;
using ProjectHub.Api.Domain.Entities;

namespace ProjectHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectMetricsService _metricsService;

    // Almacén en memoria inicial para pruebas rápidas antes de conectar EF Core / base de datos
    private static readonly List<Project> ProjectsStore = SeedProjects();

    public ProjectsController(ProjectMetricsService metricsService)
    {
        _metricsService = metricsService;
    }

    // GET /api/projects -> Resumen de todos los proyectos con progreso y estimaciones
    [HttpGet]
    public IActionResult GetAllSummaries()
    {
        var summaries = ProjectsStore
            .Select(p => _metricsService.BuildSummary(p))
            .ToList();

        return Ok(summaries);
    }

    // GET /api/projects/{id:guid} -> Detalle completo de un proyecto
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var project = ProjectsStore.FirstOrDefault(p => p.Id == id);
        if (project is null) return NotFound(new { message = "Proyecto no encontrado." });

        return Ok(new
        {
            Project = project,
            Summary = _metricsService.BuildSummary(project)
        });
    }

    // GET /api/projects/{code}/summary -> Endpoint integrable para otros proyectos por código (ej: PRJ-CORE-01)
    [HttpGet("{code}/summary")]
    public IActionResult GetSummaryByCode(string code)
    {
        var project = ProjectsStore.FirstOrDefault(p =>
            string.Equals(p.Code, code, StringComparison.OrdinalIgnoreCase));

        if (project is null) return NotFound(new { message = $"No existe un proyecto con código '{code}'." });

        return Ok(_metricsService.BuildSummary(project));
    }

    // POST /api/projects/{id:guid}/tasks -> Agrega una actividad y devuelve el nuevo resumen
    [HttpPost("{id:guid}/tasks")]
    public IActionResult AddTask(Guid id, [FromBody] CreateTaskRequest request)
    {
        var project = ProjectsStore.FirstOrDefault(p => p.Id == id);
        if (project is null) return NotFound(new { message = "Proyecto no encontrado." });

        var task = new TaskItem
        {
            ProjectId = project.Id,
            Title = request.Title,
            Status = request.Status,
            AssignedMemberName = request.AssignedMemberName,
            EstimatedHours = Math.Max(0.5, request.EstimatedHours),
            CompletionPercentage = Math.Clamp(request.CompletionPercentage, 0, 100)
        };

        project.Tasks.Add(task);

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, new
        {
            Task = task,
            Summary = _metricsService.BuildSummary(project)
        });
    }

    // POST /api/projects/{id:guid}/notes -> Agrega una nota de seguimiento
    [HttpPost("{id:guid}/notes")]
    public IActionResult AddNote(Guid id, [FromBody] CreateNoteRequest request)
    {
        var project = ProjectsStore.FirstOrDefault(p => p.Id == id);
        if (project is null) return NotFound(new { message = "Proyecto no encontrado." });

        var note = new ProjectNote
        {
            ProjectId = project.Id,
            Author = request.Author,
            Content = request.Content
        };

        project.Notes.Add(note);
        return Ok(project.Notes);
    }

    // POST /api/projects/{id:guid}/links -> Vincula con otro proyecto de la organización
    [HttpPost("{id:guid}/links")]
    public IActionResult AddLinkedProject(Guid id, [FromBody] CreateLinkRequest request)
    {
        var project = ProjectsStore.FirstOrDefault(p => p.Id == id);
        if (project is null) return NotFound(new { message = "Proyecto no encontrado." });

        var link = new LinkedProject
        {
            TargetProjectCode = request.TargetProjectCode,
            RelationType = request.RelationType,
            EndpointOrReference = request.EndpointOrReference
        };

        project.LinkedProjects.Add(link);
        return Ok(project.LinkedProjects);
    }

    private static List<Project> SeedProjects() => new()
    {
        new Project
        {
            Code = "PRJ-CORE-01",
            Name = "Portal de Gestión Organizacional",
            Description = "Plataforma interna para seguimiento de avances, equipo, notas e integraciones.",
            Status = ProjectStatus.InProgress,
            TargetEndDate = DateTime.UtcNow.Date.AddDays(20),
            Members = new()
            {
                new ProjectMember { FullName = "Ana Gómez", Role = "Backend .NET", DailyHoursAllocation = 4 },
                new ProjectMember { FullName = "Carlos Ruiz", Role = "Frontend Vue", DailyHoursAllocation = 4 }
            },
            Tasks = new()
            {
                new TaskItem { Title = "Definir entidades y métricas", Status = TaskStatusItem.Done, AssignedMemberName = "Ana Gómez", EstimatedHours = 6, CompletionPercentage = 100 },
                new TaskItem { Title = "Construir tablero en Vue 3", Status = TaskStatusItem.InProgress, AssignedMemberName = "Carlos Ruiz", EstimatedHours = 10, CompletionPercentage = 50 },
                new TaskItem { Title = "Endpoint de integración externa", Status = TaskStatusItem.Todo, AssignedMemberName = "Ana Gómez", EstimatedHours = 8, CompletionPercentage = 0 }
            },
            Notes = new()
            {
                new ProjectNote { Author = "Ana Gómez", Content = "Se acordó usar el código de proyecto como llave estable para integraciones." }
            },
            LinkedProjects = new()
            {
                new LinkedProject { TargetProjectCode = "AUTH-SVC-01", RelationType = "ConsumesApi", EndpointOrReference = "/api/auth/users" }
            }
        }
    };
}

public record CreateTaskRequest(
    string Title,
    TaskStatusItem Status,
    string? AssignedMemberName,
    double EstimatedHours,
    int CompletionPercentage
);

public record CreateNoteRequest(string Author, string Content);

public record CreateLinkRequest(
    string TargetProjectCode,
    string RelationType,
    string? EndpointOrReference
);
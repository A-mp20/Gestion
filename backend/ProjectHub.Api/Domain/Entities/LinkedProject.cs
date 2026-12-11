namespace ProjectHub.Api.Domain.Entities;
public class LinkedProject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TargetProjectCode { get; set; } = string.Empty; // Código de otro proyecto de la organización
    public string RelationType { get; set; } = "DependsOn"; // Ej: "DependsOn", "ConsumesApi", "SharesData"
    public string? EndpointOrReference { get; set; }
}
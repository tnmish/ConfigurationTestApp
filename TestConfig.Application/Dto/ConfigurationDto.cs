using TestConfig.Domain.Enums;

namespace TestConfig.Application.Dto;

public record ConfigurationDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public DateTime Created { get; init; }
    public Guid CreatedBy { get; init; }
    public DateTime Updated { get; init; }
    public Guid UpdatedBy { get; init; }
    public int VersionNumber { get; init; }
    public SettingsDto Settings { get; init; }
}
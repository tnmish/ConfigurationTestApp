using TestConfig.Domain.Enums;

namespace TestConfig.Application.Dto;

public record SettingsDto
{
    public HotKey[] HotKeys { get; init; } = [];
    public required string Font { get; init; } 
    public required string ColorScheme { get; init; }
}
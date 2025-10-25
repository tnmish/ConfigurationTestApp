using TestConfig.Application.Dto;
using TestConfig.Domain.Entities;

namespace TestConfig.Application.Extensions;

public static class ConfigurationExtension
{
    public static ConfigurationDto MapToDto (this Configuration configuration)
    {
        var dto = new ConfigurationDto
        {
            Id = configuration.Id,
            Name = configuration.Name,
            Created = configuration.Created,
            Updated = configuration.ActualVersion.Created,
            CreatedBy = configuration.CreatedBy,
            UpdatedBy = configuration.ActualVersion.CreatedBy,
            Settings = new SettingsDto
            {
                HotKeys = configuration.ActualVersion.Settings.HotKeys.ToArray(),
                Font = configuration.ActualVersion.Settings.Font,
                ColorScheme = configuration.ActualVersion.Settings.ColorScheme
            }
        };
        return dto;
    }
}
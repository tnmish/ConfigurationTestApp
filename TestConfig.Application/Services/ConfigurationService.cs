using Microsoft.AspNetCore.SignalR;
using TestConfig.Application.Interfaces;
using TestConfig.Application.Dto;
using TestConfig.Application.Extensions;
using TestConfig.Application.Hubs;
using TestConfig.Domain.DomainServices;
using TestConfig.Domain.Interfaces;
using TestConfig.Domain.Entities;

namespace TestConfig.Application.Services;

public class ConfigurationService(
    IConfigurationRepository repository,
    IDomainConfigService domainConfigService,
    INotifyService notifyService) : IConfigurationService
{
    private readonly IConfigurationRepository _repository = repository;
    private readonly IDomainConfigService _domainConfigService = domainConfigService;
    private readonly INotifyService _notifyService = notifyService;

    public async Task<Guid> CreateConfiguration(string name, Guid createdBy, SettingsDto settings)
    {
        var config = new Configuration(
            name,
            createdBy,
            settings.HotKeys.ToHashSet(),
            settings.Font,
            settings.ColorScheme
        );

        var exists = await _domainConfigService.CheckNameExistsAsync(config);
        if (exists)
        {
            throw new Exception("Configuration with the same name already exists");
        }

        var configId = await _repository.AddAsync(config);

        foreach (var @event in config.DomainEvents)
        {
            await _notifyService.NotifyAsync(@event);
        }

        return configId;
    }

    public async Task<bool> UpdateConfiguration(Guid id, Guid updatedBy, SettingsDto settings)
    {
        var config = await repository.GetByIdAsync(id);
        if (config == null)
        {
            throw new Exception("Configuration not found");
        }

        var updated = config.Update(
            updatedBy,
            settings.HotKeys.ToHashSet(),
            settings.Font,
            settings.ColorScheme
        );
        if (!updated)
        {
            return false;
        }

        await _repository.UpdateAsync(config);

        foreach (var @event in config.DomainEvents)
        {
            await _notifyService.NotifyAsync(@event);
        }

        return true;
    }

    public async Task<IEnumerable<ConfigurationDto>> GetListConfigurationsAsync(string? filterName = null,
        DateOnly? filterDateFrom = null)
    {
        var configs = await _repository.GetAllAsync(filterName, filterDateFrom);
        return configs.Select(c => c.MapToDto());
    }
}
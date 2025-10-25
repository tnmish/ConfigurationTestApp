using TestConfig.Domain.Entities;
using TestConfig.Domain.Interfaces;

namespace TestConfig.Domain.DomainServices;

public class DomainConfigService(IConfigurationRepository configurationRepository) : IDomainConfigService
{
    private readonly IConfigurationRepository _configurationRepository = configurationRepository;
    
    public async Task<bool> CheckNameExistsAsync(Configuration config)
    {
        var configs = await _configurationRepository.GetAllAsync(config.Name, userId: config.CreatedBy);
        return configs.Any(x => x.Id != config.Id 
                                && x.Name.Equals(config.Name, StringComparison.OrdinalIgnoreCase));
    }
}
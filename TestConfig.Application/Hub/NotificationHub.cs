using Microsoft.AspNetCore.SignalR;
using TestConfig.Application.Extensions;
using TestConfig.Domain.Interfaces;

namespace TestConfig.Application.Hubs;

public class NotificationHub(IConfigurationRepository configurationRepository) : Hub
{
    private readonly IConfigurationRepository _configurationRepository = configurationRepository;
    public override async Task OnConnectedAsync()
    {
        var configurations = await _configurationRepository.GetAllAsync();
        var result = configurations
            .Select(c => c.MapToDto());
        
        await Clients.Caller.SendAsync("Configurations", result);
    }
}
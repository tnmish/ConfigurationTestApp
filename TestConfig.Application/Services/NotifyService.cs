using Microsoft.AspNetCore.SignalR;
using TestConfig.Application.Hubs;
using TestConfig.Application.Interfaces;
using TestConfig.Domain.Interfaces;

namespace TestConfig.Application.HubServices;

public class NotifyService(IHubContext<NotificationHub> hubContext) : INotifyService
{
    private readonly IHubContext<NotificationHub> _hubContext = hubContext;
    
    public Task NotifyAsync<T>(T message) where T : IDomainEvent
    {
        return _hubContext.Clients.All.SendAsync(message.EventName, message);
    }
}
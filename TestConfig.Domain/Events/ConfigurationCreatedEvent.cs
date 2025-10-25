using TestConfig.Domain.Interfaces;

namespace TestConfig.Domain.Events;

public class ConfigurationCreatedEvent : IDomainEvent
{
    public string EventName => "ConfigurationCreated";
    public Guid EntityId { get; set; }
    public required string Name { get; set; }
    public required Guid CreatedBy { get; set; }
}
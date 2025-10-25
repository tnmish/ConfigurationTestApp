using TestConfig.Domain.Interfaces;

namespace TestConfig.Domain.Events;

public class ConfigurationUpdatedEvent : IDomainEvent
{
    public string EventName => "ConfigurationUpdated";
    public Guid EntityId { get; set; }
    public required string Name { get; set; }
    public required Guid UpdatedBy { get; set; }
}
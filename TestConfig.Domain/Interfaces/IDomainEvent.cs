namespace TestConfig.Domain.Interfaces;

public interface IDomainEvent
{
    public string EventName { get; }
    public Guid EntityId { get; set; }
}
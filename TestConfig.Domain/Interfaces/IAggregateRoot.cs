namespace TestConfig.Domain.Interfaces;

public interface IAggregateRoot
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
}
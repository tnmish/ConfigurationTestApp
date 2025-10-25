using TestConfig.Domain.Interfaces;

namespace TestConfig.Application.Interfaces;

/// <summary>
/// Сервис для отправки уведомлений о доменных событиях.
/// </summary>
public interface INotifyService
{
    /// <summary>
    /// Отправить уведомление о доменном событии.
    /// </summary>
    /// <param name="message">Экземпляр события.</param>
    Task NotifyAsync<T>(T message) where T : IDomainEvent;
}
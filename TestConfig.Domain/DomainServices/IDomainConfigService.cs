using TestConfig.Domain.Entities;

namespace TestConfig.Domain.DomainServices;

/// <summary>
/// Доменные сервисы для работы с конфигурациями.
/// </summary>
public interface IDomainConfigService
{
    /// <summary>
    /// Проверить, существует ли конфигурация с таким именем.
    /// </summary>
    /// <param name="config">Конфигурация для проверки.</param>
    /// <returns>True, если имя уже существует, иначе false.</returns>
    Task<bool> CheckNameExistsAsync(Configuration config);
}
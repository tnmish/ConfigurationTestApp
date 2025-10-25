using TestConfig.Domain.Entities;

namespace TestConfig.Domain.Interfaces;

/// <summary>
/// Репозиторий для работы с конфигурациями.
/// </summary>
public interface IConfigurationRepository
{
    /// <summary>
    /// Получить все конфигурации с возможностью фильтрации.
    /// </summary>
    /// <param name="filterName">Фильтр по имени конфигурации.</param>
    /// <param name="filterDateFrom">Фильтр по дате создания (от).</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>Список конфигураций.</returns>
    Task<IEnumerable<Configuration>> GetAllAsync(string? filterName = null, 
        DateOnly? filterDateFrom = null,
        Guid? userId = null);

    /// <summary>
    /// Получить конфигурацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор конфигурации.</param>
    /// <returns>Конфигурация или null.</returns>
    Task<Configuration?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить новую конфигурацию.
    /// </summary>
    /// <param name="configuration">Конфигурация для добавления.</param>
    /// <returns>Идентификатор созданной конфигурации.</returns>
    Task<Guid> AddAsync(Configuration configuration);

    /// <summary>
    /// Обновить существующую конфигурацию.
    /// </summary>
    /// <param name="configuration">Конфигурация для обновления.</param>
    /// <returns>True, если обновление прошло успешно, иначе false.</returns>
    Task<bool> UpdateAsync(Configuration configuration);
}
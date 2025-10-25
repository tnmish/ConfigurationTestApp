using TestConfig.Application.Dto;

namespace TestConfig.Application.Interfaces;

/// <summary>
/// Сервис для работы с конфигурациями.
/// </summary>
public interface IConfigurationService
{
    /// <summary>
    /// Создать новую конфигурацию.
    /// </summary>
    /// <param name="name">Имя конфигурации.</param>
    /// <param name="createdBy">Идентификатор пользователя, создавшего конфигурацию.</param>
    /// <param name="settings">Настройки конфигурации.</param>
    /// <returns>Идентификатор созданной конфигурации.</returns>
    public Task<Guid> CreateConfiguration(string name, Guid createdBy, SettingsDto settings);

    /// <summary>
    /// Обновить существующую конфигурацию.
    /// </summary>
    /// <param name="id">Идентификатор конфигурации.</param>
    /// <param name="updatedBy">Идентификатор пользователя, обновившего конфигурацию.</param>
    /// <param name="settings">Новые настройки конфигурации.</param>
    /// <returns>True, если обновление прошло успешно, иначе false.</returns>
    public Task<bool> UpdateConfiguration(Guid id, Guid updatedBy, SettingsDto settings);

    /// <summary>
    /// Получить список конфигураций с возможностью фильтрации.
    /// </summary>
    /// <param name="filterName">Фильтр по имени конфигурации.</param>
    /// <param name="filterDateFrom">Фильтр по дате создания (от).</param>
    /// <returns>Список конфигураций.</returns>
    public Task<IEnumerable<ConfigurationDto>> GetListConfigurationsAsync(string? filterName = null, DateOnly? filterDateFrom = null);
}
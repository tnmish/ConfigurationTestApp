using Microsoft.AspNetCore.Mvc;
using TestConfig.Application.Dto;
using TestConfig.Application.Interfaces;

namespace TestConfigApp.Controllers;

/// <summary>
/// Контроллер для управления конфигурациями.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class ConfigurationController(IConfigurationService service) : ControllerBase
{
    private readonly IConfigurationService _service = service;
    
    /// <summary>
    /// Получить список конфигураций.
    /// </summary>
    /// <param name="filterName">Фильтр по имени конфигурации.</param>
    /// <param name="filterDateFrom">Фильтр по дате создания (от).</param>
    /// <returns>Список конфигураций.</returns>
    [HttpGet]
    public async Task<IActionResult> GetListAsync([FromQuery] string? filterName = null,
        [FromQuery] DateOnly? filterDateFrom = null)
    {
        var result = await _service.GetListConfigurationsAsync(filterName, filterDateFrom);
        return Ok(result);
    }
    
    /// <summary>
    /// Создать новую конфигурацию.
    /// </summary>
    /// <param name="name">Имя конфигурации.</param>
    /// <param name="createdBy">Идентификатор пользователя, создавшего конфигурацию.</param>
    /// <param name="settings">Настройки конфигурации.</param>
    /// <returns>Идентификатор созданной конфигурации или сообщение об ошибке.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromQuery] string name, 
        [FromQuery] Guid createdBy, 
        [FromBody] SettingsDto settings)
    {
        try
        {
            var id = await _service.CreateConfiguration(name, createdBy, settings);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка создания конфигурации: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Редактировать существующую конфигурацию.
    /// </summary>
    /// <param name="id">Идентификатор конфигурации.</param>
    /// <param name="updatedBy">Идентификатор пользователя, обновившего конфигурацию.</param>
    /// <param name="settings">Новые настройки конфигурации.</param>
    /// <returns>Результат редактирования конфигурации.</returns>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] Guid id,
        [FromQuery] Guid updatedBy, 
        [FromBody] SettingsDto settings)
    {
        try
        {
            var updated = await _service.UpdateConfiguration(id, updatedBy, settings);
            if (!updated)
            {
                return new StatusCodeResult(304);
            }
            return Ok(updated);
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка обновления конфигурации: {ex.Message}");
        }
    }
}
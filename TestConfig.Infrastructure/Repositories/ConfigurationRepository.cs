using TestConfig.Domain.Entities;
using TestConfig.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TestConfig.Infrastructure.Repositories;

public class ConfigurationRepository(ConfigDbContext dbContext) : IConfigurationRepository
{
    private readonly ConfigDbContext _dbContext = dbContext;

    public async Task<IEnumerable<Configuration>> GetAllAsync(string? filterName = null, 
        DateOnly? filterDateFrom = null,
        Guid? userId = null)
    {
        var query = _dbContext.Configurations
            .AsNoTracking();

        if (filterName != null)
        {
            query = query.Where(c => c.Name.ToLower().Contains(filterName.ToLower()));
        }
        
        if (filterDateFrom != null)
        {
            var dateFrom = filterDateFrom.Value.ToDateTime(TimeOnly.MinValue);
            var zonedDateFrom = DateTime.SpecifyKind(dateFrom, DateTimeKind.Utc);
            query = query.Where(c => c.Created.Date >= zonedDateFrom);
        }
        
        if (userId != null)
        {
            query = query.Where(c => c.CreatedBy == userId);
        }
        
        return await query.ToListAsync();
    }
    
    public async Task<Configuration?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Configurations
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Guid> AddAsync(Configuration configuration)
    {
        _dbContext.Configurations.Add(configuration);
        await _dbContext.SaveChangesAsync();
        return configuration.Id;
    }

    public async Task<bool> UpdateAsync(Configuration configuration)
    {
        _dbContext.Configurations.Update(configuration);
        var changes = await _dbContext.SaveChangesAsync();
        return changes > 0;
    }
}
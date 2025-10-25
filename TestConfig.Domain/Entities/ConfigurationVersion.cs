using TestConfig.Domain.Interfaces;

namespace TestConfig.Domain.Entities;

public class ConfigurationVersion : IEntity
{
    public Guid Id { get; private set; }
    public Guid ConfigurationId { get; private set; }
    public int VersionNumber { get; private set; }
    public bool IsActual { get; private set; }
    public DateTime Created { get; private set; }
    public Guid CreatedBy { get; private set; }
    public Settings Settings { get; private set; }
    
    private ConfigurationVersion() {}

    public ConfigurationVersion(Guid configurationId, Guid createdBy, Settings settings, int versionNumber)
    {
        Id = Guid.NewGuid();
        ConfigurationId = configurationId;
        VersionNumber = versionNumber;
        IsActual = true;
        Created = DateTime.UtcNow;
        CreatedBy = createdBy;
        Settings = settings;
    }

    public bool MarkAsNotActual()
    {
        if (!IsActual)
            return false;
        IsActual = false;
        return true;
    }
}
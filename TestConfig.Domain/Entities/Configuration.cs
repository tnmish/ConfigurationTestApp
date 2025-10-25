using TestConfig.Domain.Enums;
using TestConfig.Domain.Events;

namespace TestConfig.Domain.Entities;

public class Configuration : AggregateRoot
{
    private readonly List<ConfigurationVersion> _versions = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTime Created { get; private set; }
    public Guid CreatedBy { get; private set; }
    public IReadOnlyList<ConfigurationVersion> Versions => _versions.AsReadOnly();
    public ConfigurationVersion ActualVersion => _versions.First(v => v.IsActual);
    private Configuration() {}

    public Configuration(string name, Guid createdBy, 
        HashSet<HotKey> hotKeys, string font, string colorScheme)
    {
        Id = Guid.NewGuid();
        Name = name;
        Created = DateTime.UtcNow;
        CreatedBy = createdBy;
        
        var settings = new Settings(hotKeys, font, colorScheme);
        var version = new ConfigurationVersion(Id, createdBy, settings, _versions.Count + 1);
        _versions.Add(version);
        
        AddDomainEvent(new ConfigurationCreatedEvent()
        {
            EntityId = Id,
            Name = Name,
            CreatedBy = CreatedBy,
        });
    }
    
    public bool Update(Guid editedBy, 
        HashSet<HotKey> hotKeys, string font, string colorScheme)
    {
        var settings = new Settings(hotKeys, font, colorScheme);
        var actualVersion = _versions.First(v => v.IsActual);
        
        if (actualVersion.Settings.Equals(settings))
        {
            return false;
        }
        
        var version = new ConfigurationVersion(Id, editedBy, settings, _versions.Count + 1);
        
        _versions.Add(version);
        actualVersion.MarkAsNotActual();
        
        AddDomainEvent(new ConfigurationUpdatedEvent()
        {
            EntityId = Id,
            Name = Name,
            UpdatedBy = editedBy
        });
        
        return true;
    }
}
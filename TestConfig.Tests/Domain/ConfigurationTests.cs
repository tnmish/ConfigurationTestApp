using TestConfig.Domain.Entities;
using TestConfig.Domain.Enums;
using TestConfig.Domain.Events;

namespace TestConfig.Tests.Domain;

[TestFixture]
public class ConfigurationTests
{
    [Test]
    public void Constructor_Create_Success()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.Enter };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();

        // Act
        var config = new Configuration("TestConfig", createdBy, hotKeys, font, colorScheme);

        // Assert
        Assert.That(config.Name, Is.EqualTo("TestConfig"));
        Assert.That(config.CreatedBy, Is.EqualTo(createdBy));
        Assert.That(config.Versions, Has.Count.EqualTo(1));
        Assert.That(config.ActualVersion.IsActual);
        Assert.That(config.ActualVersion.Settings.HotKeys, Is.EqualTo(hotKeys));
        Assert.That(config.ActualVersion.Settings.Font, Is.EqualTo(font));
        Assert.That(config.ActualVersion.Settings.ColorScheme, Is.EqualTo(colorScheme));

        // Проверка события создания
        Assert.That(config.DomainEvents, Has.Count.EqualTo(1));
        var evt = config.DomainEvents[0] as ConfigurationCreatedEvent;
        Assert.That(evt, Is.Not.Null);
        Assert.That(evt.EntityId, Is.EqualTo(config.Id));
        Assert.That(evt.Name, Is.EqualTo(config.Name));
        Assert.That(evt.CreatedBy, Is.EqualTo(config.CreatedBy));
    }

    [Test]
    public void Update_AddNewVersion_Success()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.F2 };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();
        var config = new Configuration("TestConfig", createdBy, hotKeys, font, colorScheme);

        var newHotKeys = new HashSet<HotKey> { HotKey.F1 };
        var newFont = "Arial";
        var newColorScheme = "Light";
        var editedBy = Guid.NewGuid();

        // Act
        var updated = config.Update(editedBy, newHotKeys, newFont, newColorScheme);

        // Assert
        Assert.That(updated, Is.True);
        Assert.That(config.Versions, Has.Count.EqualTo(2));
        Assert.That(config.ActualVersion.IsActual);
        Assert.That(config.ActualVersion.Settings.HotKeys, Is.EqualTo(newHotKeys));
        Assert.That(config.ActualVersion.Settings.Font, Is.EqualTo(newFont));
        Assert.That(config.ActualVersion.Settings.ColorScheme, Is.EqualTo(newColorScheme));
        Assert.That(config.Versions[0].IsActual, Is.False);

        // Проверка события обновления
        Assert.That(config.DomainEvents, Has.Count.EqualTo(2));
        var evt = config.DomainEvents[1] as ConfigurationUpdatedEvent;
        Assert.That(evt, Is.Not.Null);
        Assert.That(evt.EntityId, Is.EqualTo(config.Id));
        Assert.That(evt.Name, Is.EqualTo(config.Name));
        Assert.That(evt.UpdatedBy, Is.EqualTo(editedBy));
    }

    [Test]
    public void Update_AddNewVersion_NotModified()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.F2 };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();
        var config = new Configuration("TestConfig", createdBy, hotKeys, font, colorScheme);

        // Act
        var updated = config.Update(Guid.NewGuid(), hotKeys, font, colorScheme);

        // Assert
        Assert.That(updated, Is.False);
        Assert.That(config.Versions, Has.Count.EqualTo(1));
        Assert.That(config.Versions[0].IsActual);

        // Проверка, что событие обновления не добавлено
        Assert.That(config.DomainEvents, Has.Count.EqualTo(1));
        Assert.That(config.DomainEvents[0], Is.TypeOf<ConfigurationCreatedEvent>());
    }
}
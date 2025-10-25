using NUnit.Framework;
using Moq;
using TestConfig.Domain.DomainServices;
using TestConfig.Domain.Entities;
using TestConfig.Domain.Enums;
using TestConfig.Domain.Interfaces;

namespace TestConfig.Tests.DomainService;

[TestFixture]
public class DomainConfigServiceTests
{
    [Test]
    public async Task CheckNameExistsAsync_ReturnsTrue()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.Enter };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();
        var config = new Configuration("Config1", createdBy, hotKeys, font, colorScheme);

        var existingConfig = new Configuration("Config1", createdBy, hotKeys, font, colorScheme);

        var repoMock = new Mock<IConfigurationRepository>();
        repoMock.Setup(r => r.GetAllAsync("Config1", null, createdBy))
            .ReturnsAsync(new List<Configuration> { existingConfig });

        var service = new DomainConfigService(repoMock.Object);

        // Act
        var result = await service.CheckNameExistsAsync(config);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public async Task CheckNameExistsAsync_ReturnsFalse()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.Enter };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();
        var config = new Configuration("Config1", createdBy, hotKeys, font, colorScheme);

        var repoMock = new Mock<IConfigurationRepository>();
        repoMock.Setup(r => r.GetAllAsync("Config1", null, createdBy))
            .ReturnsAsync(new List<Configuration>());

        var service = new DomainConfigService(repoMock.Object);

        // Act
        var result = await service.CheckNameExistsAsync(config);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task CheckNameExistsAsync_IgnoresCurrentConfigId()
    {
        // Arrange
        var hotKeys = new HashSet<HotKey> { HotKey.Enter };
        var font = "TimesNewRoman";
        var colorScheme = "Dark";
        var createdBy = Guid.NewGuid();
        var config = new Configuration("Config1", createdBy, hotKeys, font, colorScheme);
        
        var repoMock = new Mock<IConfigurationRepository>();
        repoMock.Setup(r => r.GetAllAsync("Config1", null, createdBy))
            .ReturnsAsync(new List<Configuration> { config });

        var service = new DomainConfigService(repoMock.Object);

        // Act
        var result = await service.CheckNameExistsAsync(config);

        // Assert
        Assert.That(result, Is.False);
    }
}
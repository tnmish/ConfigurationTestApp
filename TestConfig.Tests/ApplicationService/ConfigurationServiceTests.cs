using Moq;
using TestConfig.Application.Services;
using TestConfig.Application.Dto;
using TestConfig.Application.Interfaces;
using TestConfig.Domain.Entities;
using TestConfig.Domain.Enums;
using TestConfig.Domain.Interfaces;
using TestConfig.Domain.DomainServices;

namespace TestConfig.Tests.ApplicationService;

[TestFixture]
public class ConfigurationServiceTests
{
    [Test]
    public async Task CreateConfiguration_Success()
    {
        // Arrange
        var repoMock = new Mock<IConfigurationRepository>();
        var domainMock = new Mock<IDomainConfigService>();
        var notifyMock = new Mock<INotifyService>();
        domainMock.Setup(x => x.CheckNameExistsAsync(It.IsAny<Configuration>())).ReturnsAsync(false);
        repoMock.Setup(x => x.AddAsync(It.IsAny<Configuration>())).ReturnsAsync(Guid.NewGuid());
        notifyMock.Setup(x => x.NotifyAsync(It.IsAny<IDomainEvent>())).Returns(Task.CompletedTask);
        
        var service = new ConfigurationService(repoMock.Object, domainMock.Object, notifyMock.Object);

        var settings = new SettingsDto
        {
            HotKeys = [HotKey.Enter],
            Font = "TimesNewRoman",
            ColorScheme = "Dark"
        };

        // Act
        var result = await service.CreateConfiguration("TestConfig", Guid.NewGuid(), settings);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        repoMock.Verify(x => x.AddAsync(It.IsAny<Configuration>()), Times.Once);
        domainMock.Verify(x => x.CheckNameExistsAsync(It.IsAny<Configuration>()), Times.Once);
    }

    [Test]
    public void CreateConfiguration_Throws_NameExists()
    {
        // Arrange
        var repoMock = new Mock<IConfigurationRepository>();
        var domainMock = new Mock<IDomainConfigService>();
        var notifyMock = new Mock<INotifyService>();
        domainMock.Setup(x => x.CheckNameExistsAsync(It.IsAny<Configuration>())).ReturnsAsync(true);
        notifyMock.Setup(x => x.NotifyAsync(It.IsAny<IDomainEvent>())).Returns(Task.CompletedTask);

        var service = new ConfigurationService(repoMock.Object, domainMock.Object, notifyMock.Object);

        var settings = new SettingsDto
        {
            HotKeys = [HotKey.Enter],
            Font = "TimesNewRoman",
            ColorScheme = "Dark"
        };

        // Act & Assert
        Assert.ThrowsAsync<Exception>(async () =>
            await service.CreateConfiguration("TestConfig", Guid.NewGuid(), settings));
        repoMock.Verify(x => x.AddAsync(It.IsAny<Configuration>()), Times.Never);
        domainMock.Verify(x => x.CheckNameExistsAsync(It.IsAny<Configuration>()), Times.Once);
    }

    [Test]
    public async Task UpdateConfiguration_Success()
    {
        // Arrange
        var repoMock = new Mock<IConfigurationRepository>();
        var domainMock = new Mock<IDomainConfigService>();
        var notifyMock = new Mock<INotifyService>();
        var config = new Configuration("TestConfig", Guid.NewGuid(), [HotKey.Enter], "TimesNewRoman", "Dark");
        notifyMock.Setup(x => x.NotifyAsync(It.IsAny<IDomainEvent>())).Returns(Task.CompletedTask);

        repoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(config);
        repoMock.Setup(x => x.UpdateAsync(It.IsAny<Configuration>())).ReturnsAsync(true);

        var service = new ConfigurationService(repoMock.Object, domainMock.Object, notifyMock.Object);

        var settings = new SettingsDto
        {
            HotKeys = [HotKey.F1],
            Font = "Arial",
            ColorScheme = "Light"
        };

        // Act
        var result = await service.UpdateConfiguration(config.Id, Guid.NewGuid(), settings);

        // Assert
        Assert.That(result, Is.True);
        repoMock.Verify(x => x.GetByIdAsync(config.Id), Times.Once);
        repoMock.Verify(x => x.UpdateAsync(config), Times.Once);
    }

    [Test]
    public void UpdateConfiguration_Throws_NotFound()
    {
        // Arrange
        var repoMock = new Mock<IConfigurationRepository>();
        var domainMock = new Mock<IDomainConfigService>();
        var notifyMock = new Mock<INotifyService>();
        repoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Configuration?)null);
        notifyMock.Setup(x => x.NotifyAsync(It.IsAny<IDomainEvent>())).Returns(Task.CompletedTask);

        var service = new ConfigurationService(repoMock.Object, domainMock.Object, notifyMock.Object);

        var settings = new SettingsDto
        {
            HotKeys = [HotKey.F1],
            Font = "Arial",
            ColorScheme = "Light"
        };

        // Act & Assert
        Assert.ThrowsAsync<Exception>(async () =>
            await service.UpdateConfiguration(Guid.NewGuid(), Guid.NewGuid(), settings));
        repoMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
        repoMock.Verify(x => x.UpdateAsync(It.IsAny<Configuration>()), Times.Never);
    }
}
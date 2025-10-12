namespace UnoMarkupApp.Tests;

public class AppTests
{
    [Test]
    public void ConfigureHost_RegistersNavigationServices()
    {
        // Arrange
        var builder = UnoHost.CreateDefaultBuilder();

        // Act
        var host = App.ConfigureHost(builder).Build();

        // Assert
        Assert.That(host.Services.GetService<IRouteRegistry>(), Is.Not.Null);
        Assert.That(host.Services.GetService<NavigationConfiguration>(), Is.Not.Null);
    }

    [Test]
    public void RegisterRoutes_RegistersExpectedRoutesAndViews()
    {
        // Arrange
        var viewRegistry = new ViewRegistry(new ServiceCollection());
        var mockRouteRegistry = new Mock<IRouteRegistry>();

        // Act
        App.RegisterRoutes(viewRegistry, mockRouteRegistry.Object);

        // Assert
        Assert.That(viewRegistry.FindByViewModel<ShellViewModel>(), Is.Not.Null);
        Assert.That(viewRegistry.FindByViewModel<MainViewModel>(), Is.Not.Null);
        Assert.That(viewRegistry.FindByViewModel<SecondViewModel>(), Is.Not.Null);
        mockRouteRegistry.Verify(r => r.Register(It.IsAny<RouteMap>()), Times.Once);
    }
}

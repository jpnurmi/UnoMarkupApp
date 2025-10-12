namespace UnoMarkupApp.Tests;

public class MainViewModelTests
{
    private Mock<INavigator> _navigatorMock = null!;

    [SetUp]
    public void Setup()
    {
        _navigatorMock = new Mock<INavigator>();

        var serviceProviderMock = new Mock<IServiceProvider>();
        var routeResolverMock = new Mock<IRouteResolver>();

        serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IRouteResolver)))
            .Returns(routeResolverMock.Object);

        _navigatorMock.As<IInstance<IServiceProvider>>()
            .SetupGet(i => i.Instance)
            .Returns(serviceProviderMock.Object);
    }

    [Test]
    public void When_Initialized_Then_TitleIsSetToMain()
    {
        // Arrange
        var viewModel = new MainViewModel(_navigatorMock.Object);

        // Assert
        Assert.That(viewModel.Title, Is.EqualTo("Main"));
    }

    [Test]
    public void When_GoToSecondCommandIsExecuted_Then_NavigatorNavigatesToSecondViewModel()
    {
        // Arrange
        var name = "Test Name";
        var viewModel = new MainViewModel(_navigatorMock.Object)
        {
            Name = name
        };

        // Act
        viewModel.GoToSecond.Execute(null);

        // Assert
        _navigatorMock.Verify(
            n => n.NavigateAsync(
                It.Is<NavigationRequest>(req =>
                    req.Sender == viewModel &&
                    (req.Route.Data![string.Empty] as Entity)!.Name == "Test Name"
                )),
            Times.Once);
    }
}

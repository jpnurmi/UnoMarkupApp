namespace MyUnoApp.RuntimeTests;

[TestClass]
[RunsOnUIThread]
public class MainPageTests
{
    [TestMethod]
    public async Task Given_MainPage_When_GoToSecond_Then_NavigateToSecondPage()
    {
        // Arrange
        var navigatorMock = new Mock<INavigator>();
        var serviceProviderMock = new Mock<IServiceProvider>();
        var routeResolverMock = new Mock<IRouteResolver>();

        serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IRouteResolver)))
            .Returns(routeResolverMock.Object);

        navigatorMock.As<IInstance<IServiceProvider>>()
            .SetupGet(i => i.Instance)
            .Returns(serviceProviderMock.Object);

        var mainViewModel = new MainViewModel(navigatorMock.Object)
        {
            Name = "Test"
        };

        UnitTestsUIContentHelper.EmbeddedTestRoot.SetContent(new MainPage(mainViewModel));

        // Act
        await (mainViewModel.GoToSecond as AsyncRelayCommand)!.ExecuteAsync(null);

        // Assert
        navigatorMock.Verify(
            n => n.NavigateAsync(
                It.Is<NavigationRequest>(req =>
                    req.Sender == mainViewModel &&
                    (req.Route.Data![string.Empty] as Entity)!.Name == mainViewModel.Name
                )),
            Times.Once());
    }
}

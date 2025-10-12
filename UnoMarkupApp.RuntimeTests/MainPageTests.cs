namespace UnoMarkupApp.RuntimeTests;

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

        var mainPage = new MainPage(mainViewModel);
        UnitTestsUIContentHelper.EmbeddedTestRoot.SetContent(mainPage);
        var button = mainPage.FindFirstDescendant<Button>()?
            .GetAutomationPeer()
            .GetPattern(PatternInterface.Invoke) as IInvokeProvider;

        // Act
        button?.Invoke();
        await UnitTestsUIContentHelper.WaitForIdle();

        // Assert
        Assert.IsNotNull(button);
        navigatorMock.Verify(
            n => n.NavigateAsync(
                It.Is<NavigationRequest>(req =>
                    req.Sender == mainViewModel &&
                    (req.Route.Data![string.Empty] as Entity)!.Name == mainViewModel.Name
                )),
            Times.Once());
    }

    [TestMethod]
    public async Task Given_MainPage_When_TitleChanges_Then_TextBlockUpdates()
    {
        // Arrange
        var navigatorMock = new Mock<INavigator>();
        var mainViewModel = new MainViewModel(navigatorMock.Object)
        {
            Name = "Initial Title"
        };

        var mainPage = new MainPage(mainViewModel);
        UnitTestsUIContentHelper.EmbeddedTestRoot.SetContent(mainPage);

        // Act - Wait for the UI to render and bindings to update
        await UnitTestsUIContentHelper.WaitForIdle();

        // Assert - Initial state
        var titleTextBlock = mainPage.FindFirstDescendant<TextBlock>(d => d.Text == "Initial Title");
        Assert.IsNotNull(titleTextBlock, "TextBlock with name 'Title' not found.");
        Assert.AreEqual("Initial Title", titleTextBlock.Text);

        // Act - Change the ViewModel property
        mainViewModel.Name = "Updated Title";
        await UnitTestsUIContentHelper.WaitForIdle();

        // Assert - Updated state
        Assert.AreEqual("Updated Title", titleTextBlock.Text);
    }
}

namespace UnoMarkupApp.Tests;

public class ShellViewModelTests
{
    [Test]
    public void When_Created_Then_Nothing()
    {
        // Arrange
        var navigatorMock = new Mock<INavigator>();

        // Act
        var viewModel = new ShellViewModel(navigatorMock.Object);

        // Assert
        Assert.That(viewModel, Is.Not.Null);
    }
}

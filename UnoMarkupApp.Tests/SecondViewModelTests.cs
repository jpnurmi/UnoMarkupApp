namespace UnoMarkupApp.Tests;

public class SecondViewModelTests
{
    [Test]
    public void When_Created_Then_EntityIsSet()
    {
        // Arrange
        var entity = new Entity("Test Name");

        // Act
        var viewModel = new SecondViewModel(entity);

        // Assert
        Assert.That(viewModel.Entity, Is.EqualTo(entity));
    }
}

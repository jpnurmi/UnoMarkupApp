namespace UnoMarkupApp.Tests;

public class EntityTests
{
    [Test]
    public void Name_ShouldBeSet_WhenEntityIsCreated()
    {
        // Arrange
        var name = "name";

        // Act
        var entity = new Entity(name);

        // Assert
        Assert.That(entity.Name, Is.EqualTo(name));
    }
}

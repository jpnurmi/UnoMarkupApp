namespace UnoMarkupApp.RuntimeTests;

[TestClass]
[RunsOnUIThread]
public class ShellTests
{
    [TestMethod]
    public void Given_Shell_Then_ContentControlIsNotNull()
    {
        // Act
        var shell = new Shell();

        // Assert
        Assert.IsNotNull(shell.ContentControl);
        Assert.IsInstanceOfType(shell.ContentControl, typeof(ContentControl));
    }
}

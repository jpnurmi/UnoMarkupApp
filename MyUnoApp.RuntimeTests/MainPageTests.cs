namespace MyUnoApp.RuntimeTests;

[TestClass]
[RunsOnUIThread]
public class MainPageTests
{
    [TestMethod]
    public void Foo()
    {
        // Arrange & Act
        var mainPage = new MainPage();

        // Assert
        Assert.IsNotNull(mainPage);
        Assert.IsInstanceOfType(mainPage, typeof(Page));
    }
}

namespace UnoMarkupApp.RuntimeTests;

[TestClass]
[RunsOnUIThread]
public class SecondPageTests
{
    [TestMethod]
    public void SecondPage_DisplaysEntityNameFromViewModel()
    {
        // Arrange
        var entity = new Entity("Test Entity Name");
        var viewModel = new SecondViewModel(entity);

        // Act
        var page = new SecondPage(viewModel);
        UnitTestsUIContentHelper.EmbeddedTestRoot.SetContent(page);

        // Assert
        var textBlock = page.FindFirstDescendant<TextBlock>(d => d.Text == entity.Name);
        Assert.IsNotNull(textBlock);
    }
}

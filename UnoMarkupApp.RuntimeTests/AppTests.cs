namespace UnoMarkupApp.RuntimeTests;

[TestClass]
[RunsOnUIThread]
public class AppTests
{
    [TestMethod]
    public void BuildResources_LoadsXamlControlsResources()
    {
        // Arrange
        var resources = new ResourceDictionary();
        var builder = new ResourceDictionaryBuilder(resources);

        // Act
        App.BuildResources(builder);

        // Assert
        Assert.IsNotEmpty(resources.MergedDictionaries.OfType<XamlControlsResources>());
    }
}

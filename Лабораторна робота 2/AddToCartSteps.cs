using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;

namespace SauceDemo.Tests;

[Binding]
public sealed class AddToCartSteps
{
    private IWebDriver? driver;
    private InventoryPage inventory = null!;
    private string inventoryPrice = "";

    [Given("I sign in to SauceDemo as a standard shopper")]
    public void SignIn()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1280,1000");

        var driverDirectory = Environment.GetEnvironmentVariable("CHROMEDRIVER_DIRECTORY");
        driver = string.IsNullOrWhiteSpace(driverDirectory)
            ? new ChromeDriver(options)
            : new ChromeDriver(driverDirectory, options);

        var address = Environment.GetEnvironmentVariable("SAUCE_BASE_URL") ?? "https://www.saucedemo.com/";
        inventory = new LoginPage(driver).SignIn(new Uri(address), "standard_user", "secret_sauce");
    }

    [When(@"I add ""(.*)"" to the cart")]
    public void AddProduct(string product) => inventoryPrice = inventory.AddProduct(product);

    [Then(@"the cart badge shows (\d+) item")]
    public void AssertBadge(int count) => Assert.That(inventory.BadgeCount, Is.EqualTo(count.ToString()));

    [Then(@"the cart contains exactly one ""(.*)"" with the inventory price")]
    public void AssertCart(string product) =>
        Assert.That(inventory.OpenCart().ReadItems(),
            Is.EqualTo(new[] { new CartItem(product, inventoryPrice, "1") }));

    [AfterScenario]
    public void CloseBrowser() => driver?.Dispose();
}

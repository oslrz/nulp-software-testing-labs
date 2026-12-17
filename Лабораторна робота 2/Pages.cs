using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Tests;

internal abstract class Page(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;

    protected T WaitFor<T>(Func<IWebDriver, T> condition)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(12));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait.Until(condition);
    }

    protected IWebElement Visible(By locator) =>
        WaitFor(browser => browser.FindElements(locator).FirstOrDefault(element => element.Displayed))!;
}

internal sealed class LoginPage(IWebDriver driver) : Page(driver)
{
    public InventoryPage SignIn(Uri baseUri, string userName, string password)
    {
        Driver.Navigate().GoToUrl(baseUri);
        Visible(By.Id("user-name")).SendKeys(userName);
        Visible(By.Id("password")).SendKeys(password);
        Visible(By.Id("login-button")).Click();
        var inventory = new InventoryPage(Driver);
        inventory.WaitUntilLoaded();
        return inventory;
    }
}

internal sealed class InventoryPage(IWebDriver driver) : Page(driver)
{
    private static readonly By ProductRows = By.ClassName("inventory_item");
    private static readonly By ProductName = By.ClassName("inventory_item_name");
    private static readonly By CartLink = By.ClassName("shopping_cart_link");

    public void WaitUntilLoaded() => Visible(By.Id("inventory_container"));

    public string AddProduct(string name)
    {
        var row = WaitFor(browser => browser.FindElements(ProductRows)
            .FirstOrDefault(element => element.FindElement(ProductName).Text == name))!;
        var price = row.FindElement(By.ClassName("inventory_item_price")).Text;
        row.FindElement(By.CssSelector("button[data-test^='add-to-cart-']")).Click();
        return price;
    }

    public string BadgeCount => Visible(By.ClassName("shopping_cart_badge")).Text;

    public CartPage OpenCart()
    {
        Visible(CartLink).Click();
        return new CartPage(Driver);
    }
}

internal sealed record CartItem(string Name, string Price, string Quantity);

internal sealed class CartPage(IWebDriver driver) : Page(driver)
{
    public CartItem[] ReadItems()
    {
        Visible(By.Id("cart_contents_container"));
        return Driver.FindElements(By.ClassName("cart_item"))
            .Select(item => new CartItem(
                item.FindElement(By.ClassName("inventory_item_name")).Text,
                item.FindElement(By.ClassName("inventory_item_price")).Text,
                item.FindElement(By.ClassName("cart_quantity")).Text))
            .ToArray();
    }
}

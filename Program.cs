using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;


class Program
{
    static void Main(string[] args)
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            // 1. Open demo login page
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
            driver.Manage().Window.Maximize();

            // 2. Enter username & password
            driver.FindElement(By.Id("username")).SendKeys("tomsmith");
            driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
            driver.FindElement(By.CssSelector("button.radius")).Click();

            // 3. Verify login success
            var message = driver.FindElement(By.Id("flash")).Text;
            Console.WriteLine("Login message: " + message);

            // 4. Perform an action AFTER login (example: open "Secure Area")
            // Instead of logout, let’s click a link inside the secure area
            driver.FindElement(By.LinkText("Elemental Selenium")).Click();

            Console.WriteLine("✅ Action performed successfully. Browser will stay open.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Test failed: " + ex.Message);
        }
        finally
        {
            // ⚠️ Do NOT logout
            // ⚠️ Do NOT close the browser
            // driver.Quit(); <-- intentionally removed
        }
    }
}

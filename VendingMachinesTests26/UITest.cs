using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace VendingMachinesTests26
{
    public class Tests
    {
        [TestCase]
        public void titleRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "http://localhost:5173/";
            Assert.That(webDriver.Title, Is.EqualTo("ЛК франчайзера"));
            webDriver.Close();
            webDriver.Quit();
        }

        [TestCase]
        public void logoRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "http://localhost:5173/";

            webDriver.FindElement(By.Id("my-machines")).Click();
            Assert.That(webDriver.Url, Contains.Substring("/ta"));

            webDriver.Close();
            webDriver.Quit();
        }

        [TestCase]
        public void machinesRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "http://localhost:5173/";

            webDriver.FindElement(By.Id("my-maintenances")).Click();
            Assert.That(webDriver.Url, Contains.Substring("/working"));

            webDriver.Close();
            webDriver.Quit();
        }

        [TestCase]
        public void maintenancesRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "http://localhost:5173/";

            webDriver.FindElement(By.Id("my-schedule")).Click();
            Assert.That(webDriver.Url, Contains.Substring("/maintenances"));

            webDriver.Close();
            webDriver.Quit();
        }

        [TestCase]
        public void changeLangRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "http://localhost:5173/";

            webDriver.FindElement(By.Id("en-btn")).Click();
            Assert.That(webDriver.FindElement(By.Id("my-schedule")).Text == "Work schedule");

            webDriver.Close();
            webDriver.Quit();
        }
    }
}

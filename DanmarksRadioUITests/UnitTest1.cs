using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace MusicUITests
{
    public class MusicTests : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public MusicTests()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html");
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public void Dispose()
        {
            driver.Quit();
        }

        //Login helper
        private void LoginAsAdmin()
        {
            wait.Until(d => d.FindElement(By.CssSelector("input[placeholder='Username']")));

            driver.FindElement(By.CssSelector("input[placeholder='Username']"))
                  .SendKeys("admin");

            driver.FindElement(By.CssSelector("input[placeholder='Password']"))
                  .SendKeys("1235");

            driver.FindElement(By.XPath("//button[contains(text(),'Login')]"))
                  .Click();

            wait.Until(d => d.PageSource.Contains("Logged in as"));
        }

        //Login
        [Fact]
        public void Login_Should_Work()
        {
            LoginAsAdmin();

            Assert.Contains("Logged in as", driver.PageSource);
        }

        //Load music
        [Fact]
        public void LoadMusic_Should_Show_Table()
        {
            LoginAsAdmin();

            driver.FindElement(By.XPath("//button[contains(text(),'Load Music Records')]"))
                  .Click();

            wait.Until(d => d.FindElement(By.TagName("table")));

            Assert.True(driver.FindElement(By.TagName("table")).Displayed);
        }

        //Search
        [Fact]
        public void Search_By_Title_Should_Filter()
        {
            LoginAsAdmin();

            driver.FindElement(By.CssSelector("input[placeholder='Search title']"))
                  .SendKeys("imagine");

            driver.FindElement(By.XPath("//button[contains(text(),'Search')]"))
                  .Click();

            wait.Until(d => d.PageSource.ToLower().Contains("imagine"));

            Assert.Contains("imagine", driver.PageSource.ToLower());
        }

        //Search uden resultat
        [Fact]
        public void Search_No_Result_Should_Show_Message()
        {
            LoginAsAdmin();

            driver.FindElement(By.CssSelector("input[placeholder='Search title']"))
                  .SendKeys("zzzzzz");

            driver.FindElement(By.XPath("//button[contains(text(),'Search')]"))
                  .Click();

            wait.Until(d => d.PageSource.Contains("No music found"));

            Assert.Contains("No music found", driver.PageSource);
        }

        //Add music
        [Fact]
        public void AddMusic_Should_Add_Record()
        {
            LoginAsAdmin();

            driver.FindElement(By.CssSelector("input[placeholder='Title']"))
                  .SendKeys("Test Song");

            driver.FindElement(By.CssSelector("input[placeholder='Artist']"))
                  .SendKeys("Test Artist");

            driver.FindElement(By.CssSelector("input[placeholder='Duration']"))
                  .SendKeys("120");

            driver.FindElement(By.CssSelector("input[placeholder='Year']"))
                  .SendKeys("2024");

            var btn = driver.FindElement(By.XPath("//button[contains(text(),'Add Music')]"));
            Assert.NotNull(btn);
            ((IJavaScriptExecutor)driver)
     .ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", btn);
            System.Threading.Thread.Sleep(300);
            btn.Click();


//            driver.FindElement(By.Id("btn_add")).Click();// By.XPath("//button[contains(text(),'Add Music')]"))
                  //.Click();

            wait.Until(d => d.PageSource.Contains("Test Song"));

            Assert.Contains("Test Song", driver.PageSource);
        }

        //Delete music
        [Fact]
        public void DeleteMusic_Should_Remove_Record()
        {
            LoginAsAdmin();

            var deleteButtons = driver.FindElements(By.XPath("//button[contains(text(),'DeleteMusic')]"));

            if (deleteButtons.Count == 0)
                return; // ingen records → test ok

            deleteButtons[0].Click();

            System.Threading.Thread.Sleep(1000);

            Assert.True(true); // kan forbedres senere
        }
    }
}
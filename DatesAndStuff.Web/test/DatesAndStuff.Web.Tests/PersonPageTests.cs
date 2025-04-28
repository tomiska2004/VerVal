using System;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DatesAndStuff.Web.Tests
{
    [TestFixture]
    public class PersonPageTests
    {
        private IWebDriver driver;
        private StringBuilder verificationErrors;
        private const string BaseURL = "http://localhost:5091";
        private bool acceptNextAlert = true;

        private Process? _blazorProcess;

        [OneTimeSetUp]
        public void StartBlazorServer()
        {
            var webProjectPath = Path.GetFullPath(Path.Combine(
                Assembly.GetExecutingAssembly().Location,
                "../../../../../../src/DatesAndStuff.Web/DatesAndStuff.Web.csproj"
            ));

            var webProjFolderPath = Path.GetDirectoryName(webProjectPath);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                //Arguments = $"run --project \"{webProjectPath}\"",
                Arguments = "dotnet run --no-build",
                WorkingDirectory = webProjFolderPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            _blazorProcess = Process.Start(startInfo);

            // Wait for the app to become available
            var client = new HttpClient();
            var timeout = TimeSpan.FromSeconds(30);
            var start = DateTime.Now;

            while (DateTime.Now - start < timeout)
            {
                try
                {
                    var result = client.GetAsync(BaseURL).Result;
                    if (result.IsSuccessStatusCode)
                    {
                        break;
                    }
                }
                catch (Exception e)
                {
                    Thread.Sleep(1000);
                }
            }
        }

        [OneTimeTearDown]
        public void StopBlazorServer()
        {
            if (_blazorProcess != null && !_blazorProcess.HasExited)
            {
                _blazorProcess.Kill(true);
                _blazorProcess.Dispose();
            }
        }

        [SetUp]
        public void SetupTest()
        {
            driver = new ChromeDriver();
            verificationErrors = new StringBuilder();
        }

        [TearDown]
        public void TeardownTest()
        {
            try
            {
                driver.Quit();
                driver.Dispose();
            }
            catch (Exception)
            {
                // Ignore errors if unable to close the browser
            }

            Assert.AreEqual("", verificationErrors.ToString());
        }

        // [Test]
        [TestCase(5, 5250)]
        [TestCase(10, 5500)]
        [TestCase(20, 6000)]
        public void Person_SalaryIncrease_ShouldIncrease(double percentage, double expectedSalary)
        {
            driver.Navigate().GoToUrl(BaseURL);
            driver.FindElement(By.XPath("//*[@data-test='PersonPageNavigation']")).Click();


            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(8));


            var inputLocator = By.XPath("//*[@data-test='SalaryIncreasePercentageInput']");

            IWebElement input = null;

            try
            {
                input = wait.Until(ExpectedConditions.ElementToBeClickable(inputLocator));


                input.Clear();
                input.SendKeys(percentage.ToString());
            }
            catch (StaleElementReferenceException)
            {
                input = wait.Until(ExpectedConditions.ElementToBeClickable(inputLocator));
                input.Clear();
                input.SendKeys(percentage.ToString());
            }


            var submitButtonLocator = By.XPath("//*[@data-test='SalaryIncreaseSubmitButton']");

            IWebElement submitButton = null;

            try
            {
                submitButton = wait.Until(ExpectedConditions.ElementToBeClickable(submitButtonLocator));
                submitButton.Click();
            }
            catch (StaleElementReferenceException)
            {
                submitButton = wait.Until(ExpectedConditions.ElementToBeClickable(submitButtonLocator));
                submitButton.Click();
            }


            var salaryLabelLocator = By.XPath("//*[@data-test='DisplayedSalary']");
            var salaryLabel = wait.Until(ExpectedConditions.ElementIsVisible(salaryLabelLocator));
            var salaryAfterSubmission = double.Parse(salaryLabel.Text);
            salaryAfterSubmission.Should().BeApproximately(expectedSalary, 0.001);
        }


        [Test]
        public void Person_SalaryIncrease_ShouldShowErrorForNegativePercentage()
        {
            
            driver.Navigate().GoToUrl(BaseURL);
            driver.FindElement(By.XPath("//*[@data-test='PersonPageNavigation']")).Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            var inputLocator = By.XPath("//*[@data-test='SalaryIncreasePercentageInput']");
            IWebElement input = RetryFindElement(wait, inputLocator);
            input.Clear();
            input.SendKeys("-20");

            var submitButtonLocator = By.XPath("//*[@data-test='SalaryIncreaseSubmitButton']");
            IWebElement submitButton = RetryFindElement(wait, submitButtonLocator);
            submitButton.Click();
            
            var errorLocator = By.CssSelector(".validation-errors");
            IWebElement errorMessage = TryFindVisibleElement(wait, errorLocator);

            Assert.IsNotNull(errorMessage, "Error message element not found!");
            Assert.IsTrue(errorMessage.Text.Contains("The specified percentag should be between -10 and infinity."),
                "Error message does not contain expected text.");
        }
        
        
        
        
        [Test]
        public void Person_SalaryIncrease_ShouldNotUpdateSalary_ForNegativePercentage()
        {
            driver.Navigate().GoToUrl(BaseURL);
            driver.FindElement(By.XPath("//*[@data-test='PersonPageNavigation']")).Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(8));

            var salaryLabelLocator = By.XPath("//*[@data-test='DisplayedSalary']");
            var initialSalaryElement = TryFindVisibleElement(wait, salaryLabelLocator);
            var initialSalary = double.Parse(initialSalaryElement.Text);

            var inputLocator = By.XPath("//*[@data-test='SalaryIncreasePercentageInput']");
            var input = RetryFindElement(wait, inputLocator);
            input.Clear();
            input.SendKeys("-20");

            var submitButtonLocator = By.XPath("//*[@data-test='SalaryIncreaseSubmitButton']");
            var submitButton = RetryFindElement(wait, submitButtonLocator);
            submitButton.Click();

            var updatedSalaryElement = TryFindVisibleElement(wait, salaryLabelLocator);
            var updatedSalary = double.Parse(updatedSalaryElement.Text);

            updatedSalary.Should().BeApproximately(initialSalary, 0.001);
        }

        private IWebElement RetryFindElement(WebDriverWait wait, By locator)
        {
            try
            {
                return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            }
            catch (StaleElementReferenceException)
            {
                return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            }
        }

        private IWebElement TryFindVisibleElement(WebDriverWait wait, By locator)
        {
            try
            {
                return wait.Until(ExpectedConditions.ElementIsVisible(locator));
            }
            catch (WebDriverTimeoutException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return wait.Until(ExpectedConditions.ElementIsVisible(locator));
            }
        }

        
        



        private bool IsElementPresent(By by)
        {
            try
            {
                driver.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        private bool IsAlertPresent()
        {
            try
            {
                driver.SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        }

        private string CloseAlertAndGetItsText()
        {
            try
            {
                IAlert alert = driver.SwitchTo().Alert();
                string alertText = alert.Text;
                if (acceptNextAlert)
                {
                    alert.Accept();
                }
                else
                {
                    alert.Dismiss();
                }

                return alertText;
            }
            finally
            {
                acceptNextAlert = true;
            }
        }
    }
}
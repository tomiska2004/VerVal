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

        [Test]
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


        [Test]
        public void WizzAir_ShouldHaveAtLeastTwoFlights_NextWeek_TGMtoBUD()
        {
            var options = new ChromeOptions();
            
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);
            options.AddArgument("--disable-blink-features=AutomationControlled");

            using var driver = new ChromeDriver(options);
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            driver.Navigate().GoToUrl("https://wizzair.com/");
            
            try
            {
                var acceptCookiesButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("onetrust-accept-btn-handler")));
                acceptCookiesButton.Click();
            }
            catch (WebDriverTimeoutException)
            {
            }


            var oneWayRadio = wait.Until(ExpectedConditions.ElementIsVisible(
                By.CssSelector("input[data-test='oneway']")));
            oneWayRadio.Click();
            
            var fromInput =
                wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[placeholder='Origin']")));
            fromInput.Click();
            fromInput.SendKeys("Tirgu Mures");
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//mark[contains(text(),'Tirgu Mures')]")))
                .Click();
            
            var toInput =
                wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[placeholder='Destination']")));
            toInput.Click();
            toInput.SendKeys("Budapest");
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//mark[contains(text(),'Budapest')]")))
                .Click();


            var searchButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("button[data-test='flight-search-submit']")));
            searchButton.Click();
            
            string origin = "TGM";
            string destination = "BUD";
            string date = "2025-05-06";
            DateTime today = DateTime.Today;
        
            
            DateTime newDate = today.AddDays(7);

            TestContext.WriteLine("New date: " + newDate.ToString("yyyy-MM-dd"));
            string passengers = "1/0/0";

            string directUrl =
                $"https://wizzair.com/en-gb/booking/select-flight/{origin}/{destination}/{newDate.ToString("yyyy-MM-dd")}/null/{passengers}/null";
            driver.Navigate().GoToUrl(directUrl);

            Console.WriteLine(driver.Url);
            TestContext.WriteLine(driver.Url);
            
            Console.WriteLine(driver.Url);
            TestContext.WriteLine(driver.Url);
            


            TestContext.WriteLine("📅 Napokat listázzuk...");
            try
            {
                Console.WriteLine("📅 Megpróbáljuk kilistázni az összes elérhető napot...");

                
                var days = wait.Until(driver =>
                {
                    var elements = driver.FindElements(By.CssSelector("div.column"));
                    return elements.Count > 0 ? elements : null;
                });
                TestContext.WriteLine("📅 Napokat listázzuk...");

                TestContext.WriteLine($"📦 Napok száma betöltve: {days.Count}");
                
                int activeIndex = -1;
                for (int i = 0; i < days.Count; i++)
                {
                    string classAttr = days[i].GetAttribute("class") ?? "";

                    TestContext.WriteLine($"🔍 Nap index: {i}, class: {classAttr}");

                    if (classAttr.Contains("is-active"))
                    {
                        activeIndex = i;
                        TestContext.WriteLine($"✅ Aktív nap megtalálva: index {activeIndex}");
                        break;
                    }
                }

                if (activeIndex == -1)
                {
                    throw new Exception("❌ Aktív nap nem található a listában.");
                }
                
                int targetIndex = activeIndex + 7;

                if (targetIndex >= days.Count)
                {
                    TestContext.WriteLine($"⚠️ Cél index ({targetIndex}) túlmegy a napok listáján. Csökkentés...");
                    targetIndex = days.Count - 1;
                }

                string targetClass = days[targetIndex].GetAttribute("class") ?? "";
                TestContext.WriteLine($"🎯 7 nappal későbbi nap index: {targetIndex}, class: {targetClass}");
                
                if (targetClass.Contains("is-no-flight"))
                {
                    targetIndex += 1;
                    TestContext.WriteLine($"🔄 A 7. nap is aktív, lépünk 8. napra: új index: {targetIndex}");
                }

                if (targetIndex >= days.Count)
                {
                    throw new Exception("❌ A 7/8 nappal későbbi nap nem elérhető (index túlcsordul).");
                }
                
                TestContext.WriteLine($"🖱️ Kattintás a kiválasztott napra (index: {targetIndex})...");
                
                

                var targetDaySelector = $"div.column:nth-child({targetIndex + 1})"; // +1 mert nth-child 1-alapú
                
                TestContext.WriteLine("✅ Nap sikeresen kiválasztva.");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine("‼️ Hiba történt a nap kiválasztása közben: " + ex.Message);
                throw;
            }
            var listDivs = driver.FindElements(By.CssSelector("div[data-test*='flight-select-flight']"));

            
            if (listDivs.Count == 3)//van a szuloje is
            {
                Console.WriteLine("✅ SUCCESS: 2 list div found.");
            }
            else
            {
                Console.WriteLine($"❌ FAILED: Expected 1 list div, but found {listDivs.Count}.");
                throw new Exception($"❌ FAILED: Expected 2 list div, but found {listDivs.Count}.");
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
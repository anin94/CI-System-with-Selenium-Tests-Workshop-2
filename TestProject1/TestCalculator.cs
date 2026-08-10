using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;

namespace TestProject1
{
    [TestFixture]
    public class TestCalculator
    {
        private IWebDriver driver = null!;

        private IWebElement textBoxFirstNum = null!;
        private IWebElement textBoxSecondNum = null!;
        private IWebElement dropDownOperation = null!;
        private IWebElement calcBtn = null!;
        private IWebElement resetBtn = null!;
        private IWebElement divResult = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            ChromeOptions options = new ChromeOptions();
            // Ensure Chrome runs in headless mode
            options.AddArguments("headless");
            // Bypass OS security model
            options.AddArguments("no-sandbox");
            // Overcome limited resource problems
            options.AddArguments("disable-dev-shm-usage");
            // Applicable to Windows OS only
            options.AddArguments("disable-gpu");
            // Set window size to ensure elements are visible
            options.AddArguments("window-size=1920x1080");
            // Disable extensions
            options.AddArguments("disable-extensions");
            // Remote debugging port
            options.AddArguments("remote-debugging-port=9222");

            driver = new ChromeDriver(options);

            driver.Manage().Timeouts().ImplicitWait =
                TimeSpan.FromSeconds(10);

            // AppContext.BaseDirectory обикновено е:
            // TestProject1\bin\Debug\net8.0\
            //
            // С три ".." се връщаме до:
            // TestProject1\
            string projectDirectory = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    ".."));

            string calculatorPath = Path.Combine(
                projectDirectory,
                "Calculator",
                "number-calculator.html");

            Console.WriteLine(
                $"Calculator path: {calculatorPath}");

            Console.WriteLine(
                $"File exists: {File.Exists(calculatorPath)}");

            Assert.That(
                File.Exists(calculatorPath),
                Is.True,
                $"Calculator HTML file was not found: {calculatorPath}");

            string calculatorUrl =
                new Uri(calculatorPath).AbsoluteUri;

            driver.Navigate().GoToUrl(calculatorUrl);

            textBoxFirstNum =
                driver.FindElement(By.Id("number1"));

            dropDownOperation =
                driver.FindElement(By.Id("operation"));

            textBoxSecondNum =
                driver.FindElement(By.Id("number2"));

            calcBtn =
                driver.FindElement(By.Id("calcButton"));

            resetBtn =
                driver.FindElement(By.Id("resetButton"));

            divResult =
                driver.FindElement(By.Id("result"));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        private void PerformCalculation(
            string firstNumber,
            string operation,
            string secondNumber,
            string expectedResult)
        {
            resetBtn.Click();

            if (!string.IsNullOrEmpty(firstNumber))
            {
                textBoxFirstNum.SendKeys(firstNumber);
            }

            if (!string.IsNullOrEmpty(secondNumber))
            {
                textBoxSecondNum.SendKeys(secondNumber);
            }

            if (!string.IsNullOrEmpty(operation))
            {
                SelectElement operationSelect =
                    new SelectElement(dropDownOperation);

                operationSelect.SelectByText(operation);
            }

            calcBtn.Click();

            Assert.That(
                divResult.Text,
                Is.EqualTo(expectedResult));
        }

        [Test]
        [TestCase(
            "5",
            "+ (sum)",
            "10",
            "Result: 15")]

        [TestCase(
            "3.5",
            "- (subtract)",
            "1.2",
            "Result: 2.3")]

        [TestCase(
            "2e2",
            "* (multiply)",
            "1.5",
            "Result: 300")]

        [TestCase(
            "5",
            "/ (divide)",
            "0",
            "Result: Infinity")]

        [TestCase(
            "invalid",
            "+ (sum)",
            "10",
            "Result: invalid input")]

        public void TestNumberCalculator(
            string firstNumber,
            string operation,
            string secondNumber,
            string expectedResult)
        {
            PerformCalculation(
                firstNumber,
                operation,
                secondNumber,
                expectedResult);
        }
    }
}
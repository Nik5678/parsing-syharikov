using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Collections.ObjectModel;

namespace parsing_syharikov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Url = "https://spimex.com/markets/oil_products/trades/results";
            Thread.Sleep(6000);
            IWebElement Checkbox = driver.FindElement(By.CssSelector("#terms_of_use > input:nth-child(4)"));
            Checkbox.Click();
            List<string> Summer_url = new List<string>();
            List<string> all_url = new List<string>();

            for (int i = 1; i < 8; i++)
            {
                string url = $"https://spimex.com/markets/oil_products/trades/results/?page=page-{i}";
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
                wait.Until(d => d.FindElement(By.TagName("body")));
                ReadOnlyCollection<IWebElement> allLinks = driver.FindElements(
                    By.XPath("//*[contains(@class, 'accordeon-inner__item-title link xls')]"));
                foreach (IWebElement link in allLinks)
                {
                    string href = link.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href) && href.Contains("https://spimex.com/upload"))
                    {
                        all_url.Add(href);
                    }
                }
            }
            foreach (string url in all_url)
            {
                int startIndex = url.IndexOf("oil_xls_") + 8;
                if (startIndex < 8) continue;

                string year = url.Substring(startIndex, 4);
                string month = url.Substring(startIndex + 4, 2);

                if (year == "2025" && (month == "06" || month == "07" || month == "08"))
                {
                    Summer_url.Add(url);
                }
            }
            foreach (string url in Summer_url)
            {
                driver.Navigate().GoToUrl(url);
            }
            driver.Close();
        }
    }
}

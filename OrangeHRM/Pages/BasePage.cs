using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Framework.Utilities;

namespace Framework.Pages
{
	public class BasePage
	{
		protected IWebDriver Driver;
		protected int DefaultTimeoutSeconds = 10;

		public BasePage(IWebDriver driver) => Driver = driver;

		protected By GetBy(string locatorKey)
		{
			var value = ConfigReader.Read("Locators", locatorKey);

			if (locatorKey.EndsWith("_XPATH")) return By.XPath(value);
			if (locatorKey.EndsWith("_CSS")) return By.CssSelector(value);
			if (locatorKey.EndsWith("_ID")) return By.Id(value);
			if (locatorKey.EndsWith("_NAME")) return By.Name(value);
			if (locatorKey.EndsWith("_CLASS")) return By.ClassName(value);

			throw new ArgumentException($"Unsupported locator suffix: {locatorKey}");
		}

		protected WebDriverWait Wait(int? timeout = null)
			=> new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout ?? DefaultTimeoutSeconds));

		public IWebElement WaitForVisible(string locatorKey, int? timeout = null)
			=> Wait(timeout).Until(ExpectedConditions.ElementIsVisible(GetBy(locatorKey)));

		public IWebElement WaitForClickable(string locatorKey, int? timeout = null)
			=> Wait(timeout).Until(ExpectedConditions.ElementToBeClickable(GetBy(locatorKey)));

		public void Click(string locatorKey, int? timeout = null)
			=> WaitForClickable(locatorKey, timeout).Click();

		public void Type(string locatorKey, string text, int? timeout = null, bool clear = true)
		{
			var el = WaitForVisible(locatorKey, timeout);
			if (clear) el.Clear();
			if (text != null) el.SendKeys(text);
		}

		public string GetText(string locatorKey, int? timeout = null)
			=> WaitForVisible(locatorKey, timeout).Text.Trim();

		public void WaitForUrlContains(string fragment, int timeoutSeconds = 10)
		{
			var wait = Wait(timeoutSeconds);
			wait.Until(d => d.Url.Contains(fragment));
		}

		public void WaitForDomReady(int timeoutSeconds = 10)
		{
			var wait = Wait(timeoutSeconds);
			wait.Until(d =>
				((IJavaScriptExecutor)d)
					.ExecuteScript("return document.readyState")?.ToString() == "complete"
			);
		}

		public void SafeClick(string locatorKey, int timeoutSeconds = 10, int attempts = 3)
		{
			Exception last = null;

			for (int i = 1; i <= attempts; i++)
			{
				try
				{
					var el = WaitForClickable(locatorKey, timeoutSeconds);
					((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
					el.Click();
					return;
				}
				catch (Exception ex) when (
					ex is StaleElementReferenceException ||
					ex is ElementClickInterceptedException ||
					ex is ElementNotInteractableException)
				{
					last = ex;
				}
			}

			throw last;
		}

	}
}

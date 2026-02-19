using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;
using Framework.Utilities;

namespace Framework.Core
{
	public static class DriverFactory
	{
		public static IWebDriver Create()
		{
			var browser = Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
			var headless = (Environment.GetEnvironmentVariable("HEADLESS") ?? "false")
				.Equals("true", StringComparison.OrdinalIgnoreCase);

			Log.Logger.Information("Initializing WebDriver. Browser={Browser}, Headless={Headless}",
				browser, headless);

			return browser.ToLower() switch
			{
				"firefox" => CreateFirefox(headless),
				_ => CreateChrome(headless),
			};
		}

		private static IWebDriver CreateChrome(bool headless)
		{
			// Match the installed Chrome version
			new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);

			var options = new ChromeOptions();
			options.AddArgument("--start-maximized");
			options.AddArgument("--disable-notifications");
			options.AddArgument("--disable-infobars");
			options.AddArgument("--disable-gpu");
			options.AddArgument("--no-sandbox");
			options.AddArgument("--disable-dev-shm-usage");

			if (headless)
			{
				options.AddArgument("--headless=new");
				options.AddArgument("--window-size=1920,1080");
			}

			return new ChromeDriver(options);
		}

		private static IWebDriver CreateFirefox(bool headless)
		{
			new DriverManager().SetUpDriver(new FirefoxConfig(), VersionResolveStrategy.Latest);

			var options = new FirefoxOptions();
			if (headless)
				options.AddArgument("--headless");

			return new FirefoxDriver(options);
		}
	}
}
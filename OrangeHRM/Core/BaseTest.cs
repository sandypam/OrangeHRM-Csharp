using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using Framework.Utilities;

namespace Framework.Core
{
	public abstract class BaseTest
	{
		protected IWebDriver Driver;

		[SetUp]
		public void Setup()
		{
			Driver = DriverFactory.Create();

			Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(0);
			Driver.Manage().Window.Maximize();

			Log.Logger.Information("START TEST: {TestName}",
				TestContext.CurrentContext.Test.Name);

			LogBrowserInfo();
		}

		[TearDown]
		public void Teardown()
		{
			var status = TestContext.CurrentContext.Result.Outcome.Status;

			if (status == TestStatus.Failed)
			{
				SaveScreenshot();

				Log.Logger.Error("TEST FAILED: {TestName}\nMessage: {Message}",
					TestContext.CurrentContext.Test.Name,
					TestContext.CurrentContext.Result.Message);
			}
			else if (status == TestStatus.Passed)
			{
				Log.Logger.Information("TEST PASSED: {TestName}",
					TestContext.CurrentContext.Test.Name);
			}
			else
			{
				Log.Logger.Information("TEST FINISHED: {TestName} with status {Status}",
					TestContext.CurrentContext.Test.Name,
					status);
			}

			Driver?.Dispose();
			Driver = null;
		}

		private void SaveScreenshot()
		{
			try
			{
				if (Driver is not ITakesScreenshot screenshotTaker)
					return;

				var screenshotsDir = Path.Combine(
					TestContext.CurrentContext.WorkDirectory, "Screenshots");

				Directory.CreateDirectory(screenshotsDir);

				var fileName = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
				var fullPath = Path.Combine(screenshotsDir, fileName);

				screenshotTaker.GetScreenshot().SaveAsFile(fullPath);

				TestContext.AddTestAttachment(fullPath, "Failure Screenshot");

				Log.Logger.Information("Screenshot saved: {Path}", fullPath);
			}
			catch (Exception ex)
			{
				Log.Logger.Warning("Failed to capture screenshot: {Error}", ex.Message);
			}
		}

		private void LogBrowserInfo()
		{
			try
			{
				if (Driver is not RemoteWebDriver remote)
					return;

				var caps = remote.Capabilities;

				var browserName = caps.GetCapability("browserName")?.ToString();
				var browserVersion = caps.GetCapability("browserVersion")?.ToString();
				var platform = caps.GetCapability("platformName")?.ToString();

				Log.Logger.Information(
					"BROWSER INFO: {BrowserName} {BrowserVersion} on {Platform}",
					browserName ?? "Unknown",
					browserVersion ?? "Unknown",
					platform ?? "Unknown"
				);
			}
			catch (Exception ex)
			{
				Log.Logger.Warning("Unable to read browser capabilities: {Error}", ex.Message);
			}
		}
	}
}

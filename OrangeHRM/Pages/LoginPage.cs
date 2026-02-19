using OpenQA.Selenium;
using Framework.Utilities;

namespace Framework.Pages
{
	public class LoginPage : BasePage
	{
		public LoginPage(IWebDriver driver) : base(driver) { }

		public void Open()
		{
			var url = ConfigReader.Read("basic info", "testsiteurl");
			Driver.Navigate().GoToUrl(url);
		}

		public void Login(string username, string password)
		{
			Type("username_NAME", username);
			Type("password_NAME", password);
			Click("loginButton_XPATH");
		}

		public string Title() => GetText("pageTitle_XPATH");

		public string ErrorMessage() => GetText("invalidLoginMessage_XPATH");
	}
}

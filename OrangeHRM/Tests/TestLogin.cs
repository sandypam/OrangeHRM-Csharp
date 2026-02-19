using NUnit.Framework;
using Framework.Pages;
using Framework.Utilities;
using Framework.Core;

namespace Tests
{
	public class TestLogin : BaseTest
	{
		[Test]
		public void LoginSuccessful()
		{
			var lp = new LoginPage(Driver);
			lp.Open();

			var (user, pass) = Credentials.Get();
			lp.Login(user, pass);

			Assert.That(lp.Title(), Is.EqualTo("Dashboard"));
		}

		[TestCase("Test@FailedTest.com", "badPassword", TestName = "LoginFailed_invalidUser")]
		[TestCase("Admin", "wrong", TestName = "LoginFailed_wrongPassword")]
		public void LoginFailed(string username, string password)
		{
			var lp = new LoginPage(Driver);
			lp.Open();

			lp.Login(username, password);

			Assert.That(lp.ErrorMessage(), Does.Contain("Invalid credentials"));
		}
	}
}

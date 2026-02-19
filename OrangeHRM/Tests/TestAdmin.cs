using NUnit.Framework;
using Framework.Pages;
using Framework.Utilities;
using Framework.Core;

namespace Tests.Testcases
{
	public class TestAdmin : BaseTest
	{
		[Test, Retry(2)]
		public void SearchForUser_FindsAdmin()
		{
			var login = new LoginPage(Driver);
			login.Open();

			var (user, pass) = Credentials.Get();
			login.Login(user, pass);

			var admin = new AdminPage(Driver).Open();
			admin.SearchUser("Admin");

			var row = admin.FindUserRow("Admin");
			Assert.That(row, Is.Not.Null, "Expected to find user 'Admin' in the results table.");
		}
	}
}

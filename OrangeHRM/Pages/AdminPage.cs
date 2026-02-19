using OpenQA.Selenium;
using Framework.Utilities;

namespace Framework.Pages
{
	public class AdminPage : BasePage
	{
		public AdminPage(IWebDriver driver) : base(driver) { }

		public AdminPage Open()
		{
			Click("adminLink_XPATH");

			// Wait for admin page input
			WaitForVisible("admin_search_userName_XPATH", 15);
			return this;
		}

		public void SearchUser(string username)
		{
			Type("admin_search_userName_XPATH", username);
			Click("admin_submit_Button_XPATH");

			// Wait for results table to be visible
			WaitForVisible("admin_table_XPATH", 15);

			// Wait for headers to have text
			WaitForTableHeadersToLoad();
		}

		public IWebElement FindUserRow(string username)
		{
			var table = WaitForVisible("admin_table_XPATH", 15);

			var headerBy = GetBy("admin_table_headers_XPATH");
			var rowBy = GetBy("admin_table_rows_XPATH");
			var cellBy = GetBy("admin_table_cells_XPATH");

			return TableUtils.FindRowByColumnValue(
				table,
				headerBy,
				rowBy,
				cellBy,
				columnName: "Username",
				expectedValue: username
			);
		}

		private void WaitForTableHeadersToLoad(int timeoutSeconds = 15)
		{
			var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));

			wait.Until(_ =>
			{
				var table = Driver.FindElement(GetBy("admin_table_XPATH"));
				var headers = table.FindElements(GetBy("admin_table_headers_XPATH"));
				return headers.Any(h => !string.IsNullOrWhiteSpace(h.Text) ||
									   h.FindElements(By.XPath(".//*[normalize-space()]")).Any());
			});
		}
	}
}

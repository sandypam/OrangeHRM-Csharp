namespace Framework.Utilities
{
	public static class Credentials
	{
		public static (string user, string pass) Get()
		{
			var user = System.Environment.GetEnvironmentVariable("ORANGEHRM_USERNAME");
			var pass = System.Environment.GetEnvironmentVariable("ORANGEHRM_PASSWORD");

			if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
				throw new System.Exception("Missing ORANGEHRM_USERNAME / ORANGEHRM_PASSWORD");

			return (user, pass);
		}
	}
}

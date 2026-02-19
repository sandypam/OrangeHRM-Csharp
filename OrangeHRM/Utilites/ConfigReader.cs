using Microsoft.Extensions.Configuration;

namespace Framework.Utilities
{
	public static class ConfigReader
	{
		private static readonly IConfigurationRoot _config;

		static ConfigReader()
		{
			var basePath = AppDomain.CurrentDomain.BaseDirectory;

			var builder = new ConfigurationBuilder()
				.SetBasePath(basePath)
				.AddIniFile(Path.Combine("Config", "config.ini"), optional: false, reloadOnChange: true)
				// Adds environment variables into the same config system
				.AddEnvironmentVariables();

			_config = builder.Build();
		}

		public static string Read(string section, string key)
		{
			// 1) Environment variable override using SECTION__KEY
			// Example: BASIC_INFO__TESTSITEURL overrides [basic info] testsiteurl
			var envKey = $"{section}__{key}".Replace(" ", "_").ToUpperInvariant();
			var envValue = Environment.GetEnvironmentVariable(envKey);

			if (!string.IsNullOrWhiteSpace(envValue))
				return envValue;

			// 2) Fall back to ini file
			var iniValue = _config[$"{section}:{key}"];

			if (string.IsNullOrWhiteSpace(iniValue))
				throw new FileNotFoundException(
					$"Missing config value [{section}] {key}. " +
					$"Tried env var '{envKey}' and config.ini.");

			return iniValue;
		}
	}
}

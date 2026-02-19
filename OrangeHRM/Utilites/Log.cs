using Serilog;

namespace Framework.Utilities
{
	public static class Log
	{
		static Log()
		{
			var logsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
			Directory.CreateDirectory(logsDir);

			var logPath = Path.Combine(logsDir, "test-.log");

			Serilog.Log.Logger = new LoggerConfiguration()
				.MinimumLevel.Debug()
				.WriteTo.Console()
				.WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
				.CreateLogger();
		}

		public static ILogger Logger => Serilog.Log.Logger;
	}
}

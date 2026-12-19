using Serilog;

namespace ProjectItCompanyTimeTracking
{
	internal static class Program
	{
		/// <summary>
		/// Главная точка входа для приложения.
		/// </summary>
		[STAThread]
		static void Main()
		{
			AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

			Log.Logger = new LoggerConfiguration()
				.MinimumLevel.Information()
				.WriteTo.Console()
				.WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
				.CreateLogger();

			try
			{
				Log.Information("Запуск приложения");
				ApplicationConfiguration.Initialize();
				Application.Run(new MainForm());
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "Приложение упало с критической ошибкой");
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}
	}
}
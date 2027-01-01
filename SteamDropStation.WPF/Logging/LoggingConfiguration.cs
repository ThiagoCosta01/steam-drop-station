using Serilog;
using System.IO;

namespace SteamDropStation.WPF.Logging;

public static class LoggingConfiguration
{
    public static ILogger CreateLogger()
    {
        var logDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "Logs");

        Directory.CreateDirectory(logDirectory);

        return new LoggerConfiguration()
            .MinimumLevel.Information()

            .WriteTo.Console()

            .WriteTo.File(
                Path.Combine(logDirectory, "steamdropstation-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true)

            .CreateLogger();
    }
}
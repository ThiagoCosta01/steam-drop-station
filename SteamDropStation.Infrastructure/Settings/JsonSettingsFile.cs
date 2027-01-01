using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Models;
using System.Text.Json;

namespace SteamDropStation.Infrastructure.Settings;

internal static class JsonSettingsFile
{
    private static readonly object SyncRoot = new();

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    public static string GetDefaultPath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "SteamDropStation", "settings.json");
    }

    public static AppSettings Load(string filePath, ILogger logger)
    {
        lock (SyncRoot)
        {
            return LoadCore(filePath, logger);
        }
    }

    public static void Update(string filePath, ILogger logger, Action<AppSettings> mutate)
    {
        lock (SyncRoot)
        {
            var settings = LoadCore(filePath, logger);
            mutate(settings);
            SaveCore(filePath, settings);
        }
    }

    private static AppSettings LoadCore(string filePath, ILogger logger)
    {
        if (!File.Exists(filePath))
        {
            return new AppSettings();
        }

        try
        {
            var json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new AppSettings();
            }

            return JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions) ?? new AppSettings();
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Falha ao ler arquivo de configurações {SettingsFilePath}. Usando padrões.",
                filePath);

            return new AppSettings();
        }
    }

    private static void SaveCore(string filePath, AppSettings settings)
    {
        var directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(settings, SerializerOptions);
        File.WriteAllText(filePath, json);
    }
}

internal sealed class AppSettings
{
    public string? ManualTransformicePath { get; set; }

    public List<SavedAppIdEntry> SavedAppIds { get; set; } = [];

    public string? Theme { get; set; }
}

using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;

namespace SteamDropStation.Infrastructure.Settings;

public class JsonThemePreferenceStore : IThemePreferenceStore
{
    public const string DarkTheme = "Dark";
    public const string LightTheme = "Light";

    private readonly ILogger<JsonThemePreferenceStore> _logger;
    private readonly string _settingsFilePath;

    public JsonThemePreferenceStore(ILogger<JsonThemePreferenceStore> logger)
        : this(logger, JsonSettingsFile.GetDefaultPath())
    {
    }

    internal JsonThemePreferenceStore(
        ILogger<JsonThemePreferenceStore> logger,
        string settingsFilePath)
    {
        _logger = logger;
        _settingsFilePath = settingsFilePath;
    }

    public string GetTheme()
    {
        var settings = JsonSettingsFile.Load(_settingsFilePath, _logger);
        return NormalizeTheme(settings.Theme);
    }

    public void SaveTheme(string theme)
    {
        var normalized = NormalizeTheme(theme);

        JsonSettingsFile.Update(_settingsFilePath, _logger, settings =>
        {
            settings.Theme = normalized;
        });
    }

    internal static string NormalizeTheme(string? theme) =>
        string.Equals(theme?.Trim(), LightTheme, StringComparison.OrdinalIgnoreCase)
            ? LightTheme
            : DarkTheme;
}

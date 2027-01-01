using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;

namespace SteamDropStation.Infrastructure.Settings;

public class JsonTransformicePathStore : ITransformicePathStore
{
    private readonly ILogger<JsonTransformicePathStore> _logger;
    private readonly string _settingsFilePath;

    public JsonTransformicePathStore(ILogger<JsonTransformicePathStore> logger)
        : this(logger, JsonSettingsFile.GetDefaultPath())
    {
    }

    internal JsonTransformicePathStore(
        ILogger<JsonTransformicePathStore> logger,
        string settingsFilePath)
    {
        _logger = logger;
        _settingsFilePath = settingsFilePath;
    }

    public string? GetManualPath()
    {
        var settings = JsonSettingsFile.Load(_settingsFilePath, _logger);
        return string.IsNullOrWhiteSpace(settings.ManualTransformicePath)
            ? null
            : settings.ManualTransformicePath;
    }

    public void SaveManualPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        JsonSettingsFile.Update(_settingsFilePath, _logger, settings =>
        {
            settings.ManualTransformicePath = path;
        });
    }

    public void ClearManualPath()
    {
        if (!File.Exists(_settingsFilePath))
        {
            return;
        }

        JsonSettingsFile.Update(_settingsFilePath, _logger, settings =>
        {
            settings.ManualTransformicePath = null;
        });
    }
}

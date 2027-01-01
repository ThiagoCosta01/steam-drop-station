using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.Models;

namespace SteamDropStation.Infrastructure.Settings;

public class JsonSavedAppIdStore : ISavedAppIdStore
{
    private readonly ILogger<JsonSavedAppIdStore> _logger;
    private readonly string _settingsFilePath;

    public JsonSavedAppIdStore(ILogger<JsonSavedAppIdStore> logger)
        : this(logger, JsonSettingsFile.GetDefaultPath())
    {
    }

    internal JsonSavedAppIdStore(
        ILogger<JsonSavedAppIdStore> logger,
        string settingsFilePath)
    {
        _logger = logger;
        _settingsFilePath = settingsFilePath;
    }

    public IReadOnlyList<SavedAppIdEntry> GetAll()
    {
        var settings = JsonSettingsFile.Load(_settingsFilePath, _logger);
        return settings.SavedAppIds ?? [];
    }

    public void SaveAll(IReadOnlyList<SavedAppIdEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        JsonSettingsFile.Update(_settingsFilePath, _logger, settings =>
        {
            settings.SavedAppIds = [.. entries];
        });
    }
}

namespace SteamDropStation.Application.Models;

public sealed record SavedAppIdEntry(int AppId, string? Label = null);

public sealed record SaveAppIdResult(
    bool Success,
    SavedAppIdEntry? Entry = null,
    string? ErrorMessage = null);

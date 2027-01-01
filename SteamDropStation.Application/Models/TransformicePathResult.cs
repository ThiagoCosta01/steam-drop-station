namespace SteamDropStation.Application.Models;

public sealed record TransformicePathResult(string? Path, bool IsManual);

public sealed record SavePathResult(bool Success, string? NormalizedPath = null, string? ErrorMessage = null);

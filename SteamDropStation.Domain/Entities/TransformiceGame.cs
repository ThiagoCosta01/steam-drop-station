using SteamDropStation.Domain.Constants;

namespace SteamDropStation.Domain.Entities;

public class TransformiceGame : Game
{
    public string? GamePath { get; private set; }

    public TransformiceGame()
        : base(SteamConstants.TransformiceAppId, SteamConstants.TransformiceName, null)
    {
    }

    public void SetInstallationPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        GamePath = path;
    }
}

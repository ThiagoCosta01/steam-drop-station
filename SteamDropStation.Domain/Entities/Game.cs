namespace SteamDropStation.Domain.Entities;

public class Game
{
    public int AppId { get; private set; }

    public string? Name { get; private set; }

    public int? RemainingDrops { get; private set; }

    public Game(
        int appId,
        string? name = null,
        int? remainingDrops = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(appId);

        AppId = appId;
        Name = name;
        RemainingDrops = remainingDrops;
    }
}

namespace SteamDropStation.Application.Interfaces;

public interface ISteamGameInfoService
{
    Task<string?> GetGameNameAsync(int appId, CancellationToken cancellationToken = default);
}

namespace SteamDropStation.Application.Interfaces;

public interface ISteamAppIdFileService
{
    string GetAppIdFilePath(string gamePath);

    int? ReadAppId(string gamePath);

    void WriteAppId(string gamePath, int appId);
}

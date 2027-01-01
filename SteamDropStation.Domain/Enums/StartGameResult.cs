namespace SteamDropStation.Domain.Enums;

public enum StartGameResult
{
    Success,
    InvalidAppId,
    GameNotInstalled,
    InstallationRequested,
    InstallationFailed,
    GamePathNotFound,
    AppIdUpdateFailed,
    LaunchFailed,
    GenericError
}

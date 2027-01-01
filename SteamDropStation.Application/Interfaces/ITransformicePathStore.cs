namespace SteamDropStation.Application.Interfaces;

public interface ITransformicePathStore
{
    string? GetManualPath();

    void SaveManualPath(string path);

    void ClearManualPath();
}

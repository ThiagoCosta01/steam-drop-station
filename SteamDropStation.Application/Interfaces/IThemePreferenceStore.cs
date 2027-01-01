namespace SteamDropStation.Application.Interfaces;

public interface IThemePreferenceStore
{
    string GetTheme();

    void SaveTheme(string theme);
}

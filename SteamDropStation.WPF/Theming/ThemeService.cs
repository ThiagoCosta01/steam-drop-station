using SteamDropStation.Application.Interfaces;

namespace SteamDropStation.WPF.Theming;

public class ThemeService
{
    private const string DarkThemeUri = "Resources/Themes/DarkTheme.xaml";
    private const string LightThemeUri = "Resources/Themes/LightTheme.xaml";

    private readonly IThemePreferenceStore _themePreferenceStore;

    public string CurrentTheme { get; private set; } = "Dark";

    public bool IsLightTheme =>
        string.Equals(CurrentTheme, "Light", StringComparison.OrdinalIgnoreCase);

    public event EventHandler? ThemeChanged;

    public ThemeService(IThemePreferenceStore themePreferenceStore)
    {
        _themePreferenceStore = themePreferenceStore;
    }

    public void ApplySavedTheme()
    {
        var saved = _themePreferenceStore.GetTheme();
        ApplyTheme(saved, persist: false);
    }

    public void ToggleTheme()
    {
        var next = IsLightTheme ? "Dark" : "Light";
        ApplyTheme(next, persist: true);
    }

    public void ApplyTheme(string theme, bool persist = true)
    {
        var normalized = string.Equals(theme?.Trim(), "Light", StringComparison.OrdinalIgnoreCase)
            ? "Light"
            : "Dark";

        var targetUri = new Uri(
            normalized == "Light" ? LightThemeUri : DarkThemeUri,
            UriKind.Relative);

        var merged = System.Windows.Application.Current.Resources.MergedDictionaries;
        var existingThemeIndex = -1;

        for (var i = 0; i < merged.Count; i++)
        {
            var source = merged[i].Source?.OriginalString ?? string.Empty;
            if (source.Contains("Themes/DarkTheme.xaml", StringComparison.OrdinalIgnoreCase) ||
                source.Contains("Themes/LightTheme.xaml", StringComparison.OrdinalIgnoreCase))
            {
                existingThemeIndex = i;
                break;
            }
        }

        var newDictionary = new System.Windows.ResourceDictionary { Source = targetUri };

        if (existingThemeIndex >= 0)
        {
            merged[existingThemeIndex] = newDictionary;
        }
        else
        {
            merged.Insert(0, newDictionary);
        }

        CurrentTheme = normalized;

        if (persist)
        {
            _themePreferenceStore.SaveTheme(normalized);
        }

        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }
}

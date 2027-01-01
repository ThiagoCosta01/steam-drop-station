using SteamDropStation.WPF.Theming;
using System.Windows;
using System.Windows.Media;

namespace SteamDropStation.WPF;

public partial class MainWindow : Window
{
    private readonly ThemeService? _themeService;

    public MainWindow()
        : this(null)
    {
    }

    public MainWindow(ThemeService? themeService)
    {
        InitializeComponent();

        _themeService = themeService;
        if (_themeService is not null)
        {
            _themeService.ThemeChanged += (_, _) => UpdateThemeToggleVisual();
            UpdateThemeToggleVisual();
        }
    }

    private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
    {
        _themeService?.ToggleTheme();
    }

    private void UpdateThemeToggleVisual()
    {
        if (_themeService is null)
        {
            return;
        }

        if (_themeService.IsLightTheme)
        {
            ThemeToggleIcon.Data = TryFindResource("IconMoon") as Geometry;
            ThemeToggleLabel.Text = "Escuro";
            ThemeToggleBtn.ToolTip = "Alternar para modo escuro";
        }
        else
        {
            ThemeToggleIcon.Data = TryFindResource("IconSun") as Geometry;
            ThemeToggleLabel.Text = "Claro";
            ThemeToggleBtn.ToolTip = "Alternar para modo claro";
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void MainWindow_StateChanged(object sender, EventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            RootBorder.CornerRadius = new CornerRadius(0);
            RootBorder.Margin = new Thickness(7);
        }
        else
        {
            RootBorder.CornerRadius = new CornerRadius(12);
            RootBorder.Margin = new Thickness(0);
        }
    }
}

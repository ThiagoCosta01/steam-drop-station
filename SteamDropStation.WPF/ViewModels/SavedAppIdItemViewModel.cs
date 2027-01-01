using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteamDropStation.WPF.ViewModels;

public class SavedAppIdItemViewModel : INotifyPropertyChanged
{
    private string? _label;
    private bool _isActive;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int AppId { get; }

    public string? Label => _label;

    public string AppIdText => AppId.ToString(CultureInfo.InvariantCulture);

    public string DisplayTitle =>
        string.IsNullOrWhiteSpace(_label)
            ? $"AppID {AppIdText}"
            : _label;

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value)
            {
                return;
            }

            _isActive = value;
            OnPropertyChanged();
        }
    }

    public SavedAppIdItemViewModel(int appId, string? label = null, bool isActive = false)
    {
        AppId = appId;
        _label = string.IsNullOrWhiteSpace(label) ? null : label.Trim();
        _isActive = isActive;
    }

    public void SetLabel(string? label)
    {
        var normalized = string.IsNullOrWhiteSpace(label) ? null : label.Trim();

        if (string.Equals(_label, normalized, StringComparison.Ordinal))
        {
            return;
        }

        _label = normalized;
        OnPropertyChanged(nameof(Label));
        OnPropertyChanged(nameof(DisplayTitle));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

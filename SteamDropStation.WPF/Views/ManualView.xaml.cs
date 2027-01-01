using Microsoft.Win32;
using SteamDropStation.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SteamDropStation.WPF.Views;

public partial class ManualView : UserControl
{
    public ManualView()
    {
        InitializeComponent();
    }

    private void BrowseTransformiceFolder_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not ManualViewModel viewModel)
        {
            return;
        }

        var dialog = new OpenFolderDialog
        {
            Title = "Selecione a pasta de instalação do Transformice",
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            viewModel.ManualTransformicePath = dialog.FolderName;
            if (viewModel.SaveManualPathCommand.CanExecute(null))
            {
                viewModel.SaveManualPathCommand.Execute(null);
            }
        }
    }
}

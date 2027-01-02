using System.Windows;
using CheckEngine.Desktop.ViewModels;

namespace CheckEngine.Desktop;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

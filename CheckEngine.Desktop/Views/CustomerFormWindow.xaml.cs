using System.Windows;
using CheckEngine.Desktop.ViewModels;

namespace CheckEngine.Desktop.Views;

public partial class CustomerFormWindow : Window
{
    public CustomerFormWindow(CustomerFormViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = viewModel;

        // DialogResult = true zamyka okno, a ShowDialog() zwraca wtedy true.
        viewModel.Saved += () => DialogResult = true;

        // W trakcie zapisu okna nie da się zamknąć, bo nie byłoby wiadomo, czy zapis się udał.
        Closing += (_, e) => e.Cancel = viewModel.IsBusy;
    }

    // NavigationService wpisuje przez to dane klienta do edycji.
    public CustomerFormViewModel ViewModel { get; }
}

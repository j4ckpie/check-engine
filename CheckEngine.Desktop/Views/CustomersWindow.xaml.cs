using System.Windows;
using CheckEngine.Desktop.ViewModels;

namespace CheckEngine.Desktop.Views;

public partial class CustomersWindow : Window
{
    public CustomersWindow(CustomersViewModel viewModel)
    {
        InitializeComponent();

        // Od teraz każdy {Binding ...} w XAML szuka danych w tym ViewModelu.
        DataContext = viewModel;

        // Po otwarciu okna od razu pobieramy klientów.
        Loaded += async (_, _) => await viewModel.LoadCustomersCommand.ExecuteAsync(null);
    }
}

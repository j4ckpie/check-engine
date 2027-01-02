using System.Windows;

namespace CheckEngine.Desktop.Services;

// Pokazuje zwykłe okienko systemowe z przyciskami Tak i Nie.
// Napisy na przyciskach są w języku Windows, więc w angielskim będzie Yes i No.
public class MessageDialogService : IMessageDialogService
{
    public bool Confirm(string question)
    {
        var answer = MessageBox.Show(question, "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
        return answer == MessageBoxResult.Yes;
    }
}

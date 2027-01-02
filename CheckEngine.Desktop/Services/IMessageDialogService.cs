namespace CheckEngine.Desktop.Services;

// ViewModel nie zna MessageBox, więc przez ten interfejs zadaje pytanie użytkownikowi.
public interface IMessageDialogService
{
    // Zwraca true, gdy użytkownik wybrał "Tak".
    bool Confirm(string question);
}

namespace CheckEngine.API.Services;

// Prawdziwy zegar: bierze datę z systemu.
public class SystemClock : IClock
{
    public DateTime Today => DateTime.Today;
}

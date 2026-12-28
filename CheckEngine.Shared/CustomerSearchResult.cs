using CheckEngine.Shared.Models;

namespace CheckEngine.Shared;

// Jedna strona wyników wyszukiwania klientów.
public class CustomerSearchResult
{
    public List<Customer> Customers { get; set; } = [];

    // Liczba wszystkich pasujących klientów, nie tylko tych z tej strony.
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared;

// Jedna strona wyników wyszukiwania usług.
public class RepairTaskSearchResult
{
    public List<RepairTaskDto> RepairTasks { get; set; } = [];

    // Liczba wszystkich pasujących usług, nie tylko tych z tej strony.
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

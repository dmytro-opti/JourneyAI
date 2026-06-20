namespace TravellerAI.WebApi.ViewModels;

public class SearchViewModel
{
    public string? Keyword { get; set; }
    public FilterViewModel Filter { get; set; } = new();
    public List<SearchResultViewModel> Results { get; set; } = [];
}
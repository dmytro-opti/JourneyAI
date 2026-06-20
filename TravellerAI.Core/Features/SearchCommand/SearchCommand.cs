using TravellerAI.Domain.Models; // Maps to the Filter.cs you already have in Domain

namespace TravellerAI.Core.SearchCommand;   

public class SearchCommand
{
    public string? Keyword { get; set; }
    public Filter? Filter { get; set; }
}
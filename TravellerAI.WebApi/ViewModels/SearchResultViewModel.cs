namespace TravellerAI.WebApi.ViewModels;

public class SearchResultViewModel
{
    public int InstitutionId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public double OverallRating { get; set; }
    public decimal AverageCheck { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
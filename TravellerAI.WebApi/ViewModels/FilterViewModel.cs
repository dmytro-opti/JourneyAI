namespace TravellerAI.WebApi.ViewModels;

public class FilterViewModel
{
    public string? CountryName { get; set; }
    public string? CityName { get; set; }
    public double? MinRating { get; set; }
    public string? KitchenType { get; set; }
    public List<string>? DietOptions { get; set; }
    public string? PriceRange { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? HasMichelinStar { get; set; }
    public string? EventType { get; set; }
    public string? Season { get; set; }
}
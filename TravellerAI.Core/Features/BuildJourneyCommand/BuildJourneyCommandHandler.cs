using Microsoft.EntityFrameworkCore;
using VinnEatSpot.ViewModels;

namespace VinnEatSpot.Handlers;

public class SearchCommandHandler
{
    private readonly AppDbContext _dbContext;

    public SearchCommandHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Accepts the composite SearchViewModel directly from the controller
    public async Task<List<SearchResultViewModel>> HandleAsync(SearchViewModel model)
    {
        var query = _dbContext.Institutions
            .Include(i => i.Rating)
            .Include(i => i.Price)
            .Include(i => i.Menu)
            .AsQueryable();

        // 1. Text Search Filter
        if (!string.IsNullOrWhiteSpace(model.Keyword))
        {
            var keyword = model.Keyword.ToLower();
            query = query.Where(i =>
                i.Name.ToLower().Contains(keyword) ||
                i.Menu.Any(m => m.DishName.ToLower().Contains(keyword)));
        }

        // 2. Extracted values from the nested FilterViewModel
        if (model.Filter.MinRating.HasValue)
        {
            query = query.Where(i => i.Rating.OverallScore >= model.Filter.MinRating.Value);
        }

        if (model.Filter.MaxPrice.HasValue)
        {
            query = query.Where(i => i.Price.AverageAmount <= model.Filter.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(model.Filter.CityName))
        {
            query = query.Where(i => i.City.Name == model.Filter.CityName);
        }

        // 3. Mapping directly to the UI-ready SearchResultViewModel
        return await query
            .Select(i => new SearchResultViewModel
            {
                InstitutionId = i.Id,
                Name = i.Name,
                Description = i.Description,
                OverallRating = i.Rating.OverallScore,
                AverageCheck = i.Price.AverageAmount,
                Latitude = i.Place.Latitude,
                Longitude = i.Place.Longitude
            })
            .ToListAsync();
    }
}
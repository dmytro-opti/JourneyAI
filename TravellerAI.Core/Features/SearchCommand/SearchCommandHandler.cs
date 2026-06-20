using Microsoft.EntityFrameworkCore;

namespace VinnEatSpot.Handlers;

public class SearchCommandHandler
{
    private readonly AppDbContext _dbContext;

    public SearchCommandHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SearchResultDto>> HandleAsync(SearchCommand command)
    {
        // Починаємо формувати запит до таблиці закладів ('institution')
        // Include підтягує пов'язані дані (класи rating, price, menu)
        var query = _dbContext.Institutions
            .Include(i => i.Rating)
            .Include(i => i.Price)
            .Include(i => i.Menu)
            .Include(i => i.Tags)
            .AsQueryable();

        // 1. Пошук за ключовим словом (в назві або серед позицій меню)
        if (!string.IsNullOrWhiteSpace(command.Keyword))
        {
            var keyword = command.Keyword.ToLower();
            query = query.Where(i =>
                i.Name.ToLower().Contains(keyword) ||
                i.Menu.Any(m => m.DishName.ToLower().Contains(keyword))); // Дозволяє знайти "цезар" прямо в меню
        }

        // 2. Фільтр за загальним рейтингом
        if (command.MinOverallRating.HasValue)
        {
            query = query.Where(i => i.Rating.OverallScore >= command.MinOverallRating.Value);
        }

        // 3. Фільтр за атмосферою (одна з твоїх ключових фіч)
        if (command.MinAtmosphereRating.HasValue)
        {
            query = query.Where(i => i.Rating.AtmosphereScore >= command.MinAtmosphereRating.Value);
        }

        // 4. Фільтр за ціною/якістю (середній чек)
        if (command.MaxAverageCheck.HasValue)
        {
            query = query.Where(i => i.Price.AverageAmount <= command.MaxAverageCheck.Value);
        }

        // 5. Пошук за тегами або параметрами ("найкраще дещо", "жива музика")
        if (command.Tags != null && command.Tags.Any())
        {
            foreach (var tag in command.Tags)
            {
                query = query.Where(i => i.Tags.Any(t => t.Name == tag));
            }
        }

        // 6. Виконуємо запит і мапимо результат у DTO для карти
        var results = await query
            .Select(i => new SearchResultDto
            {
                InstitutionId = i.Id,
                Name = i.Name,
                Description = i.Description,
                OverallRating = i.Rating.OverallScore,
                AverageCheck = i.Price.AverageAmount,
                Latitude = i.Place.Latitude,   // З твого класу 'place' (локація)
                Longitude = i.Place.Longitude
            })
            .ToListAsync();

        return results;
    }
}
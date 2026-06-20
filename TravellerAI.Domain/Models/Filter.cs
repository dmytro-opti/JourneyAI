namespace VinnEatSpot.Models; // Або VinnEatSpot.Filters, залежно від структури твоїх папок

public class Filter
{
    // Локація
    public string? CountryName { get; set; }
    public string? CityName { get; set; }

    // Рейтинг
    public double? MinRating { get; set; }

    // Гастрономія
    // Можна використати List<string>?, якщо заклад поєднує, наприклад, італійську та японську кухні
    public string? KitchenType { get; set; }

    // Дієтичні опції (веганське, без глютену тощо). Краще списком, бо їх може бути кілька.
    public List<string>? DietOptions { get; set; }

    // Ціноутворення
    public string? PriceRange { get; set; } // Наприклад: "$", "$$", "$$$"
    public decimal? MaxPrice { get; set; }  // Використовуємо decimal для роботи з грошима

    // Нагороди
    public bool? HasMichelinStar { get; set; } // Булевий тип (true/false) ідеально підходить для цього питання

    // Події та сезонність
    public string? EventType { get; set; }
    public string? Season { get; set; }
}
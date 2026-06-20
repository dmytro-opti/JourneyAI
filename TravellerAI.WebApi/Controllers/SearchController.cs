using Microsoft.AspNetCore.Mvc;
using TravellerAI.Core.SearchCommand; // Namespace where your SearchCommandHandler lives
using TravellerAI.WebApi.ViewModels;  // Namespace where your ViewModels live

namespace TravellerAI.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")] // This makes your URL: api/search
public class SearchController : ControllerBase
{
    private readonly SearchCommandHandler _handler;

    // .NET automatically injects your SearchCommandHandler here via Dependency Injection
    public SearchController(SearchCommandHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    public async Task<IActionResult> ExecuteSearch([FromBody] SearchViewModel uiModel)
    {
        // 1. Validation Check (Optional but recommended)
        if (uiModel == null)
        {
            return BadRequest("Search criteria cannot be empty.");
        }

        // 2. Map your client-facing UI ViewModel to your Core Domain Command
        var command = new SearchCommand
        {
            Keyword = uiModel.Keyword,
            Filter = new TravellerAI.Domain.Models.Filter
            {
                CityName = uiModel.Filter.CityName,
                MinRating = uiModel.Filter.MinRating,
                MaxPrice = uiModel.Filter.MaxPrice,
                KitchenType = uiModel.Filter.KitchenType
                // Map any other filter fields you need here
            }
        };

        // 3. Send the command payload to your handler to process the database logic
        // The handler queries the database and projects the results into a List<SearchResultViewModel>
        var searchResults = await _handler.HandleAsync(command);

        // 4. Send the populated list back to your client side / UI application
        return Ok(searchResults);
    }
}

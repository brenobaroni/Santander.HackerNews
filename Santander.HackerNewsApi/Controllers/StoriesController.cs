using Microsoft.AspNetCore.Mvc;
using Santander.HackerNews.Application.UseCases;
using Santander.HackerNews.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public class StoriesController : ControllerBase
{
    private readonly GetBestStoriesUseCase _useCase;

    public StoriesController(GetBestStoriesUseCase useCase)
    {
        _useCase = useCase;
    }

    /// <summary>
    /// Returns a quantity of the bests stories from HackerNews by id. 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="quantity"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Story), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get(int id, [FromQuery] int quantity = 10)
    {
        if (quantity <= 0 || quantity > 100)
            return BadRequest("quantity must be between 1 and 100.");

        var stories = await _useCase.ExecuteAsync(id, quantity);

        return Ok(stories);
    }
}
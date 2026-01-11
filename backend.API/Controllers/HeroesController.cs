using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.API.Controllers;

[ApiController]
[Route("api/heroes")]
public class HeroesController : ControllerBase
{
    private readonly AppDbContext _context;

    public HeroesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetHeroes()
        => Ok(await _context.Heroes.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHero(int id)
    {
        var hero = await _context.Heroes
            .Include(h => h.Powers)
            .FirstOrDefaultAsync(h => h.Id == id);

        return hero == null ? NotFound() : Ok(hero);
    }

    [HttpGet("top-powers")]
    public async Task<IActionResult> GetTopHeroes()
    {
        var result = await _context.Heroes
            .Select(h => new
            {
                Hero = h.Name,
                Alias = h.Alias,
                PowersCount = h.Powers.Count
            })
            .OrderByDescending(x => x.PowersCount)
            .ToListAsync();

        return Ok(result);
    }
}

using backend.Application.DTOs;
using backend.Domain.Entities;
using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.API.Controllers;

[ApiController]
[Route("api/powers")]
public class PowersController : ControllerBase
{
    private readonly AppDbContext _context;

    public PowersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetPowers([FromQuery] int? heroId)
    {
        var query = _context.Powers
            .Include(p => p.Hero)
            .AsQueryable();

        if (heroId.HasValue)
            query = query.Where(p => p.HeroId == heroId);

        var result = await query.Select(p => new PowerDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            HeroId = p.HeroId,
            HeroName = p.Hero.Name
        }).ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePowerDto dto)
    {
        var exists = await _context.Powers
            .AnyAsync(p => p.HeroId == dto.HeroId && p.Name == dto.Name);

        if (exists)
            return BadRequest("El héroe ya tiene este poder.");

        var power = new Power
        {
            Name = dto.Name,
            Description = dto.Description,
            HeroId = dto.HeroId
        };

        _context.Powers.Add(power);
        await _context.SaveChangesAsync();

        return Ok(power);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreatePowerDto dto)
    {
        var power = await _context.Powers.FindAsync(id);
        if (power == null) return NotFound();

        power.Name = dto.Name;
        power.Description = dto.Description;
        power.HeroId = dto.HeroId;

        await _context.SaveChangesAsync();
        return Ok(power);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPowerById(int id)
    {
        var power = await _context.Powers
            .Include(p => p.Hero)
            .Where(p => p.Id == id)
            .Select(p => new PowerDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                HeroId = p.HeroId,
                HeroName = p.Hero.Name
            })
            .FirstOrDefaultAsync();

        if (power == null)
            return NotFound();

        return Ok(power);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var power = await _context.Powers.FindAsync(id);
        if (power == null) return NotFound();

        _context.Powers.Remove(power);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

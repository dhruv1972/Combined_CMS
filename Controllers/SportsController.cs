using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Authorization;

namespace CombinedCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Sport>>> GetAll()
        {
            return await _context.Sports
                .Include(s => s.SportsGears)
                .Include(s => s.Books)
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Sport>> Get(int id)
        {
            var sport = await _context.Sports
                .Include(s => s.SportsGears)
                .Include(s => s.Books)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            return sport == null ? NotFound() : sport;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Sport>> Create(Sport sport)
        {
            sport.CreatedAt = DateTime.UtcNow;
            sport.IsActive = true;
            _context.Sports.Add(sport);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = sport.Id }, sport);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, Sport sport)
        {
            if (id != sport.Id) return BadRequest();

            var existingSport = await _context.Sports.FindAsync(id);
            if (existingSport == null) return NotFound();

            existingSport.Name = sport.Name;
            existingSport.Description = sport.Description;
            existingSport.Category = sport.Category;
            existingSport.EquipmentRequirements = sport.EquipmentRequirements;
            existingSport.IsIndoor = sport.IsIndoor;
            existingSport.IsOutdoor = sport.IsOutdoor;
            existingSport.DifficultyLevel = sport.DifficultyLevel;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var sport = await _context.Sports.FindAsync(id);
            if (sport == null) return NotFound();

            sport.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}/gear")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<SportsGear>>> GetGearForSport(int id)
        {
            var sport = await _context.Sports
                .Include(s => s.SportsGears)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (sport == null) return NotFound();

            return sport.SportsGears.Where(g => g.IsAvailable).ToList();
        }

        [HttpGet("{id}/books")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooksForSport(int id)
        {
            var sport = await _context.Sports
                .Include(s => s.Books)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (sport == null) return NotFound();

            return sport.Books.Where(b => b.IsAvailable).ToList();
        }

        [HttpPost("{sportId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> LinkGear(int sportId, int gearId)
        {
            var sport = await _context.Sports.FindAsync(sportId);
            var gear = await _context.SportsGears.FindAsync(gearId);

            if (sport == null || gear == null) return NotFound();

            sport.SportsGears.Add(gear);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{sportId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> UnlinkGear(int sportId, int gearId)
        {
            var sport = await _context.Sports
                .Include(s => s.SportsGears)
                .FirstOrDefaultAsync(s => s.Id == sportId);

            if (sport == null) return NotFound();

            var gear = sport.SportsGears.FirstOrDefault(g => g.Id == gearId);
            if (gear == null) return NotFound();

            sport.SportsGears.Remove(gear);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

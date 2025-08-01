using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Authorization;

namespace CombinedCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SportsGearController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SportsGearController(AppDbContext context) => _context = context;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<SportsGear>>> GetAll() => await _context.SportsGears.Include(g => g.BookLinks).ThenInclude(l => l.Book).ToListAsync();

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<SportsGear>> Get(int id)
        {
            var gear = await _context.SportsGears.Include(g => g.BookLinks).ThenInclude(l => l.Book).FirstOrDefaultAsync(g => g.Id == id);
            return gear == null ? NotFound() : gear;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<SportsGear>> Create(SportsGear gear)
        {
            _context.SportsGears.Add(gear);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = gear.Id }, gear);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, SportsGear gear)
        {
            if (id != gear.Id) return BadRequest();
            _context.Entry(gear).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var gear = await _context.SportsGears.FindAsync(id);
            if (gear == null) return NotFound();
            _context.SportsGears.Remove(gear);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Link a book to gear
        [HttpPost("{gearId}/books/{bookId}")]
        [Authorize]
        public async Task<IActionResult> LinkBook(int gearId, int bookId)
        {
            if (!await _context.SportsGears.AnyAsync(g => g.Id == gearId) || !await _context.Books.AnyAsync(b => b.Id == bookId))
                return NotFound();
            if (await _context.BookGearLinks.AnyAsync(l => l.SportsGearId == gearId && l.BookId == bookId))
                return Conflict();
            _context.BookGearLinks.Add(new BookGearLink { SportsGearId = gearId, BookId = bookId });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Unlink a book from gear
        [HttpDelete("{gearId}/books/{bookId}")]
        [Authorize]
        public async Task<IActionResult> UnlinkBook(int gearId, int bookId)
        {
            var link = await _context.BookGearLinks.FirstOrDefaultAsync(l => l.SportsGearId == gearId && l.BookId == bookId);
            if (link == null) return NotFound();
            _context.BookGearLinks.Remove(link);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
} 
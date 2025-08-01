using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Authorization;

namespace CombinedCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BooksController(AppDbContext context) => _context = context;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll() => await _context.Books.Include(b => b.GearLinks).ThenInclude(l => l.SportsGear).ToListAsync();

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _context.Books.Include(b => b.GearLinks).ThenInclude(l => l.SportsGear).FirstOrDefaultAsync(b => b.Id == id);
            return book == null ? NotFound() : book;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, Book book)
        {
            if (id != book.Id) return BadRequest();
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Link gear to book
        [HttpPost("{bookId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> LinkGear(int bookId, int gearId)
        {
            if (!await _context.Books.AnyAsync(b => b.Id == bookId) || !await _context.SportsGears.AnyAsync(g => g.Id == gearId))
                return NotFound();
            if (await _context.BookGearLinks.AnyAsync(l => l.BookId == bookId && l.SportsGearId == gearId))
                return Conflict();
            _context.BookGearLinks.Add(new BookGearLink { BookId = bookId, SportsGearId = gearId });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Unlink gear from book
        [HttpDelete("{bookId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> UnlinkGear(int bookId, int gearId)
        {
            var link = await _context.BookGearLinks.FirstOrDefaultAsync(l => l.BookId == bookId && l.SportsGearId == gearId);
            if (link == null) return NotFound();
            _context.BookGearLinks.Remove(link);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
} 
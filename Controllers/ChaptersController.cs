using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Authorization;

namespace CombinedCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChaptersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChaptersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Chapter>>> GetAll()
        {
            return await _context.Chapters
                .Include(c => c.Book)
                .Include(c => c.GearLinks)
                    .ThenInclude(l => l.SportsGear)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Book.Title)
                .ThenBy(c => c.ChapterNumber)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Chapter>> Get(int id)
        {
            var chapter = await _context.Chapters
                .Include(c => c.Book)
                .Include(c => c.GearLinks)
                    .ThenInclude(l => l.SportsGear)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            return chapter == null ? NotFound() : chapter;
        }

        [HttpGet("book/{bookId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Chapter>>> GetByBook(int bookId)
        {
            return await _context.Chapters
                .Include(c => c.GearLinks)
                    .ThenInclude(l => l.SportsGear)
                .Where(c => c.BookId == bookId && c.IsActive)
                .OrderBy(c => c.ChapterNumber)
                .ToListAsync();
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Chapter>> Create(Chapter chapter)
        {
            // Check if book exists
            var book = await _context.Books.FindAsync(chapter.BookId);
            if (book == null) return BadRequest("Book not found");

            // Check if chapter number already exists for this book
            if (await _context.Chapters.AnyAsync(c => c.BookId == chapter.BookId && c.ChapterNumber == chapter.ChapterNumber && c.IsActive))
                return BadRequest("Chapter number already exists for this book");

            chapter.CreatedAt = DateTime.UtcNow;
            chapter.IsActive = true;
            _context.Chapters.Add(chapter);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = chapter.Id }, chapter);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, Chapter chapter)
        {
            if (id != chapter.Id) return BadRequest();

            var existingChapter = await _context.Chapters.FindAsync(id);
            if (existingChapter == null) return NotFound();

            // Check if new chapter number conflicts with existing chapters (excluding current chapter)
            if (await _context.Chapters.AnyAsync(c => c.BookId == chapter.BookId && 
                                                     c.ChapterNumber == chapter.ChapterNumber && 
                                                     c.Id != id && 
                                                     c.IsActive))
                return BadRequest("Chapter number already exists for this book");

            existingChapter.Title = chapter.Title;
            existingChapter.ChapterNumber = chapter.ChapterNumber;
            existingChapter.Summary = chapter.Summary;
            existingChapter.PageCount = chapter.PageCount;
            existingChapter.KeyTopics = chapter.KeyTopics;
            existingChapter.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var chapter = await _context.Chapters.FindAsync(id);
            if (chapter == null) return NotFound();

            chapter.IsActive = false;
            chapter.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}/gear")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<SportsGear>>> GetGearForChapter(int id)
        {
            var chapter = await _context.Chapters
                .Include(c => c.GearLinks)
                    .ThenInclude(l => l.SportsGear)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (chapter == null) return NotFound();

            return chapter.GearLinks
                .Where(l => l.IsActive && l.SportsGear.IsAvailable)
                .Select(l => l.SportsGear)
                .ToList();
        }
    }
}

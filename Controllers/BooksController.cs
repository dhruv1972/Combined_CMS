using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Authorization;
using CombinedCMS.Services;

namespace CombinedCMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            var createdBook = await _bookService.CreateBookAsync(book);
            return CreatedAtAction(nameof(Get), new { id = createdBook.Id }, createdBook);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, Book book)
        {
            if (id != book.Id) return BadRequest();
            
            var success = await _bookService.UpdateBookAsync(book);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _bookService.DeleteBookAsync(id);
            return success ? NoContent() : NotFound();
        }

        // Enhanced gear linking with additional metadata
        [HttpPost("{bookId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> LinkGear(int bookId, int gearId, [FromBody] LinkGearRequest request)
        {
            var success = await _bookService.LinkGearToBookAsync(
                bookId, 
                gearId, 
                request.ChapterReference, 
                request.Notes, 
                request.RelevanceScore);
            
            return success ? NoContent() : BadRequest();
        }

        [HttpDelete("{bookId}/gear/{gearId}")]
        [Authorize]
        public async Task<IActionResult> UnlinkGear(int bookId, int gearId)
        {
            var success = await _bookService.UnlinkGearFromBookAsync(bookId, gearId);
            return success ? NoContent() : NotFound();
        }

        [HttpGet("{id}/gear")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<SportsGear>>> GetGearForBook(int id)
        {
            var gear = await _bookService.GetGearForBookAsync(id);
            return Ok(gear);
        }

        [HttpGet("sport/{sportId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooksBySport(int sportId)
        {
            var books = await _bookService.GetBooksBySportAsync(sportId);
            return Ok(books);
        }

        [HttpGet("{id}/chapters")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Chapter>>> GetChaptersForBook(int id)
        {
            var chapters = await _bookService.GetChaptersForBookAsync(id);
            return Ok(chapters);
        }

        [HttpPost("{bookId}/chapters")]
        [Authorize]
        public async Task<ActionResult<Chapter>> CreateChapter(int bookId, Chapter chapter)
        {
            chapter.BookId = bookId;
            var createdChapter = await _bookService.CreateChapterAsync(chapter);
            return CreatedAtAction(nameof(GetChaptersForBook), new { id = bookId }, createdChapter);
        }

        [HttpPut("chapters/{chapterId}")]
        [Authorize]
        public async Task<IActionResult> UpdateChapter(int chapterId, Chapter chapter)
        {
            if (chapterId != chapter.Id) return BadRequest();
            
            var success = await _bookService.UpdateChapterAsync(chapter);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("chapters/{chapterId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteChapter(int chapterId)
        {
            var success = await _bookService.DeleteChapterAsync(chapterId);
            return success ? NoContent() : NotFound();
        }
    }

    public class LinkGearRequest
    {
        public string? ChapterReference { get; set; }
        public string? Notes { get; set; }
        public int RelevanceScore { get; set; } = 1;
    }
} 
using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;

namespace CombinedCMS.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _context.Books
                .Include(b => b.GearLinks.Where(l => l.IsActive))
                    .ThenInclude(l => l.SportsGear)
                .Include(b => b.Chapters.Where(c => c.IsActive))
                .Include(b => b.Sports)
                .Where(b => b.IsAvailable)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.GearLinks.Where(l => l.IsActive))
                    .ThenInclude(l => l.SportsGear)
                .Include(b => b.Chapters.Where(c => c.IsActive))
                .Include(b => b.Sports)
                .FirstOrDefaultAsync(b => b.Id == id && b.IsAvailable);
        }

        public async Task<Book> CreateBookAsync(Book book)
        {
            book.CreatedAt = DateTime.UtcNow;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            var existingBook = await _context.Books.FindAsync(book.Id);
            if (existingBook == null) return false;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.Category = book.Category;
            existingBook.Description = book.Description;
            existingBook.PublicationYear = book.PublicationYear;
            existingBook.Publisher = book.Publisher;
            existingBook.PageCount = book.PageCount;
            existingBook.Language = book.Language;
            existingBook.IsAvailable = book.IsAvailable;
            existingBook.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;

            book.IsAvailable = false;
            book.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SportsGear>> GetGearForBookAsync(int bookId)
        {
            return await _context.BookGearLinks
                .Where(l => l.BookId == bookId && l.IsActive)
                .Include(l => l.SportsGear)
                .Select(l => l.SportsGear)
                .Where(g => g.IsAvailable)
                .ToListAsync();
        }

        public async Task<bool> LinkBookToGearAsync(int bookId, int gearId)
        {
            return await LinkGearToBookAsync(bookId, gearId);
        }

        public async Task<bool> UnlinkBookFromGearAsync(int bookId, int gearId)
        {
            return await UnlinkGearFromBookAsync(bookId, gearId);
        }

        public async Task<bool> LinkGearToBookAsync(int bookId, int gearId, string? chapterReference = null, string? notes = null, int relevanceScore = 1)
        {
            if (!await _context.Books.AnyAsync(b => b.Id == bookId) || 
                !await _context.SportsGears.AnyAsync(g => g.Id == gearId))
                return false;

            if (await _context.BookGearLinks.AnyAsync(l => l.BookId == bookId && l.SportsGearId == gearId && l.IsActive))
                return false;

            var link = new BookGearLink
            {
                BookId = bookId,
                SportsGearId = gearId,
                ChapterReference = chapterReference,
                Notes = notes,
                RelevanceScore = relevanceScore,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.BookGearLinks.Add(link);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnlinkGearFromBookAsync(int bookId, int gearId)
        {
            var link = await _context.BookGearLinks
                .FirstOrDefaultAsync(l => l.BookId == bookId && l.SportsGearId == gearId && l.IsActive);
            
            if (link == null) return false;

            link.IsActive = false;
            link.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book>> GetBooksBySportAsync(int sportId)
        {
            return await _context.Books
                .Where(b => b.Sports.Any(s => s.Id == sportId) && b.IsAvailable)
                .Include(b => b.GearLinks)
                    .ThenInclude(l => l.SportsGear)
                .Include(b => b.Chapters)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Chapter>> GetChaptersForBookAsync(int bookId)
        {
            return await _context.Chapters
                .Where(c => c.BookId == bookId && c.IsActive)
                .OrderBy(c => c.ChapterNumber)
                .ToListAsync();
        }

        public async Task<Chapter> CreateChapterAsync(Chapter chapter)
        {
            chapter.CreatedAt = DateTime.UtcNow;
            _context.Chapters.Add(chapter);
            await _context.SaveChangesAsync();
            return chapter;
        }

        public async Task<bool> UpdateChapterAsync(Chapter chapter)
        {
            var existingChapter = await _context.Chapters.FindAsync(chapter.Id);
            if (existingChapter == null) return false;

            existingChapter.Title = chapter.Title;
            existingChapter.ChapterNumber = chapter.ChapterNumber;
            existingChapter.Summary = chapter.Summary;
            existingChapter.PageCount = chapter.PageCount;
            existingChapter.KeyTopics = chapter.KeyTopics;
            existingChapter.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteChapterAsync(int chapterId)
        {
            var chapter = await _context.Chapters.FindAsync(chapterId);
            if (chapter == null) return false;

            chapter.IsActive = false;
            chapter.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

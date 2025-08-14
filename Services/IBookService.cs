using CombinedCMS.Models;

namespace CombinedCMS.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> CreateBookAsync(Book book);
        Task<bool> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<SportsGear>> GetGearForBookAsync(int bookId);
        Task<bool> LinkBookToGearAsync(int bookId, int gearId);
        Task<bool> UnlinkBookFromGearAsync(int bookId, int gearId);
        Task<bool> LinkGearToBookAsync(int bookId, int gearId, string? chapterReference = null, string? notes = null, int relevanceScore = 1);
        Task<bool> UnlinkGearFromBookAsync(int bookId, int gearId);
        Task<IEnumerable<Book>> GetBooksBySportAsync(int sportId);
        Task<IEnumerable<Chapter>> GetChaptersForBookAsync(int bookId);
        Task<Chapter> CreateChapterAsync(Chapter chapter);
        Task<bool> UpdateChapterAsync(Chapter chapter);
        Task<bool> DeleteChapterAsync(int chapterId);
    }
}

using System.Collections.Generic;

namespace CombinedCMS.Models
{
    public class Chapter
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        
        public string Title { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public string? Summary { get; set; }
        public int PageCount { get; set; }
        public string? KeyTopics { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<BookGearLink> GearLinks { get; set; } = new List<BookGearLink>();
    }
}

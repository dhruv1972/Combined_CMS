using System.Collections.Generic;

namespace CombinedCMS.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int PublicationYear { get; set; }
        public string? Publisher { get; set; }
        public int PageCount { get; set; }
        public string? Language { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<BookGearLink> GearLinks { get; set; } = new List<BookGearLink>();
        public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
        public ICollection<Sport> Sports { get; set; } = new List<Sport>();
    }
} 
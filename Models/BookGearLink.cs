namespace CombinedCMS.Models
{
    public class BookGearLink
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int SportsGearId { get; set; }
        public SportsGear SportsGear { get; set; } = null!;

        // Enhanced properties to make this a proper entity
        public string? ChapterReference { get; set; }
        public string? Notes { get; set; }
        public int RelevanceScore { get; set; } = 1; // 1-10 scale
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
} 
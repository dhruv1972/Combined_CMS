using System.Collections.Generic;

namespace CombinedCMS.Models
{
    public class SportsGear
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public decimal? Price { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }
        public int? WeightInGrams { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<BookGearLink> BookLinks { get; set; } = new List<BookGearLink>();
        public ICollection<Sport> Sports { get; set; } = new List<Sport>();
    }
} 
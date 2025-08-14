using System.Collections.Generic;

namespace CombinedCMS.Models
{
    public class Sport
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // e.g., "Team Sports", "Individual Sports", "Extreme Sports"
        public string? EquipmentRequirements { get; set; }
        public bool IsIndoor { get; set; }
        public bool IsOutdoor { get; set; }
        public int DifficultyLevel { get; set; } = 1; // 1-10 scale
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<SportsGear> SportsGears { get; set; } = new List<SportsGear>();
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

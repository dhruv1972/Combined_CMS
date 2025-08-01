using System.Collections.Generic;

namespace CombinedCMS.Models
{
    public class SportsGear
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

        public ICollection<BookGearLink> BookLinks { get; set; } = new List<BookGearLink>();
    }
} 
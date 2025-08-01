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
        public bool IsAvailable { get; set; } = true;

        public ICollection<BookGearLink> GearLinks { get; set; } = new List<BookGearLink>();
    }
} 
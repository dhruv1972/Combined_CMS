namespace CombinedCMS.Models
{
    public class BookGearLink
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int SportsGearId { get; set; }
        public SportsGear SportsGear { get; set; } = null!;
    }
} 
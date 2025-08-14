using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Identity;

namespace CombinedCMS.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<AppDbContext>();
            using var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            using var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Clear existing data (except users and roles)
            await ClearExistingDataAsync(context);

            // Seed roles
            await SeedRolesAsync(roleManager);

            // Seed users
            await SeedUsersAsync(userManager);

            // Seed sports
            await SeedSportsAsync(context);

            // Seed sports gear
            await SeedSportsGearAsync(context);

            // Seed books
            await SeedBooksAsync(context);

            // Seed chapters
            await SeedChaptersAsync(context);

            // Seed relationships
            await SeedRelationshipsAsync(context);

            await context.SaveChangesAsync();
        }

        private static async Task ClearExistingDataAsync(AppDbContext context)
        {
            // Clear data in reverse order of dependencies
            context.BookGearLinks.RemoveRange(context.BookGearLinks);
            context.Chapters.RemoveRange(context.Chapters);
            context.Books.RemoveRange(context.Books);
            context.SportsGears.RemoveRange(context.SportsGears);
            context.Sports.RemoveRange(context.Sports);
            
            await context.SaveChangesAsync();
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<IdentityUser> userManager)
        {
            // Admin user
            var adminUser = new IdentityUser
            {
                UserName = "admin",
                Email = "admin@combinedcms.com",
                EmailConfirmed = true
            };

            if (await userManager.FindByNameAsync("admin") == null)
            {
                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Regular user
            var regularUser = new IdentityUser
            {
                UserName = "user",
                Email = "user@combinedcms.com",
                EmailConfirmed = true
            };

            if (await userManager.FindByNameAsync("user") == null)
            {
                var result = await userManager.CreateAsync(regularUser, "User123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularUser, "User");
                }
            }
        }

        private static async Task SeedSportsAsync(AppDbContext context)
        {
            if (context.Sports.Any()) return;

            var sports = new List<Sport>
            {
                new Sport { Name = "Soccer", Description = "Team sport played with a ball", Category = "Team Sports", IsIndoor = false, IsOutdoor = true, DifficultyLevel = 3 },
                new Sport { Name = "Basketball", Description = "Team sport with hoops", Category = "Team Sports", IsIndoor = true, IsOutdoor = true, DifficultyLevel = 4 },
                new Sport { Name = "Tennis", Description = "Racket sport", Category = "Individual Sports", IsIndoor = true, IsOutdoor = true, DifficultyLevel = 5 },
                new Sport { Name = "Swimming", Description = "Water sport", Category = "Individual Sports", IsIndoor = true, IsOutdoor = true, DifficultyLevel = 2 },
                new Sport { Name = "Rock Climbing", Description = "Extreme sport", Category = "Extreme Sports", IsIndoor = true, IsOutdoor = true, DifficultyLevel = 8 }
            };

            context.Sports.AddRange(sports);
            await context.SaveChangesAsync();
        }

        private static async Task SeedSportsGearAsync(AppDbContext context)
        {
            if (context.SportsGears.Any()) return;

            var soccer = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Soccer");
            var basketball = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Basketball");
            var tennis = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Tennis");

            var sportsGear = new List<SportsGear>
            {
                new SportsGear { Name = "Soccer Ball", Description = "Professional soccer ball", Category = "Balls", Brand = "Adidas", Model = "Champions League", Price = 29.99m, Size = "Size 5", Material = "Synthetic leather" },
                new SportsGear { Name = "Basketball", Description = "Official basketball", Category = "Balls", Brand = "Spalding", Model = "NBA Official", Price = 39.99m, Size = "Size 7", Material = "Composite leather" },
                new SportsGear { Name = "Tennis Racket", Description = "Professional tennis racket", Category = "Rackets", Brand = "Wilson", Model = "Pro Staff", Price = 199.99m, Size = "Standard", Material = "Graphite" },
                new SportsGear { Name = "Soccer Cleats", Description = "Professional soccer shoes", Category = "Footwear", Brand = "Nike", Model = "Mercurial", Price = 89.99m, Size = "10", Material = "Synthetic" },
                new SportsGear { Name = "Basketball Hoop", Description = "Portable basketball hoop", Category = "Equipment", Brand = "Spalding", Model = "Portable", Price = 299.99m, Size = "10ft", Material = "Steel" }
            };

            context.SportsGears.AddRange(sportsGear);
            await context.SaveChangesAsync();

            // Link gear to sports
            if (soccer != null)
            {
                var soccerBall = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Soccer Ball");
                var soccerCleats = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Soccer Cleats");
                if (soccerBall != null) soccerBall.Sports.Add(soccer);
                if (soccerCleats != null) soccerCleats.Sports.Add(soccer);
            }

            if (basketball != null)
            {
                var basketballBall = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Basketball");
                var basketballHoop = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Basketball Hoop");
                if (basketballBall != null) basketballBall.Sports.Add(basketball);
                if (basketballHoop != null) basketballHoop.Sports.Add(basketball);
            }

            if (tennis != null)
            {
                var tennisRacket = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Tennis Racket");
                if (tennisRacket != null) tennisRacket.Sports.Add(tennis);
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedBooksAsync(AppDbContext context)
        {
            if (context.Books.Any()) return;

            var soccer = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Soccer");
            var basketball = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Basketball");
            var tennis = await context.Sports.FirstOrDefaultAsync(s => s.Name == "Tennis");

            var books = new List<Book>
            {
                new Book { Title = "Soccer Training Manual", Author = "John Smith", ISBN = "978-1234567890", Category = "Training", Description = "Complete guide to soccer training", PublicationYear = 2023, Publisher = "Sports Press", PageCount = 250, Language = "English" },
                new Book { Title = "Basketball Fundamentals", Author = "Mike Johnson", ISBN = "978-0987654321", Category = "Training", Description = "Essential basketball skills", PublicationYear = 2022, Publisher = "Basketball Books", PageCount = 180, Language = "English" },
                new Book { Title = "Tennis Strategy Guide", Author = "Sarah Wilson", ISBN = "978-1122334455", Category = "Strategy", Description = "Advanced tennis strategies", PublicationYear = 2023, Publisher = "Tennis World", PageCount = 220, Language = "English" },
                new Book { Title = "Sports Psychology", Author = "Dr. Robert Brown", ISBN = "978-5566778899", Category = "Psychology", Description = "Mental preparation for sports", PublicationYear = 2021, Publisher = "Sports Science", PageCount = 300, Language = "English" },
                new Book { Title = "Equipment Maintenance", Author = "David Lee", ISBN = "978-9988776655", Category = "Maintenance", Description = "How to maintain sports equipment", PublicationYear = 2022, Publisher = "Equipment Guide", PageCount = 150, Language = "English" }
            };

            context.Books.AddRange(books);
            await context.SaveChangesAsync();

            // Link books to sports
            if (soccer != null)
            {
                var soccerBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Soccer Training Manual");
                if (soccerBook != null) soccerBook.Sports.Add(soccer);
            }

            if (basketball != null)
            {
                var basketballBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Basketball Fundamentals");
                if (basketballBook != null) basketballBook.Sports.Add(basketball);
            }

            if (tennis != null)
            {
                var tennisBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Tennis Strategy Guide");
                if (tennisBook != null) tennisBook.Sports.Add(tennis);
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedChaptersAsync(AppDbContext context)
        {
            if (context.Chapters.Any()) return;

            var soccerBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Soccer Training Manual");
            var basketballBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Basketball Fundamentals");

            var chapters = new List<Chapter>();

            if (soccerBook != null)
            {
                chapters.AddRange(new[]
                {
                    new Chapter { BookId = soccerBook.Id, Title = "Basic Skills", ChapterNumber = 1, Summary = "Fundamental soccer skills", PageCount = 30, KeyTopics = "Dribbling, Passing, Shooting" },
                    new Chapter { BookId = soccerBook.Id, Title = "Advanced Techniques", ChapterNumber = 2, Summary = "Advanced soccer techniques", PageCount = 40, KeyTopics = "Tactics, Strategy, Team Play" },
                    new Chapter { BookId = soccerBook.Id, Title = "Physical Conditioning", ChapterNumber = 3, Summary = "Fitness for soccer players", PageCount = 35, KeyTopics = "Endurance, Strength, Agility" }
                });
            }

            if (basketballBook != null)
            {
                chapters.AddRange(new[]
                {
                    new Chapter { BookId = basketballBook.Id, Title = "Shooting Fundamentals", ChapterNumber = 1, Summary = "Basic shooting techniques", PageCount = 25, KeyTopics = "Form, Accuracy, Free Throws" },
                    new Chapter { BookId = basketballBook.Id, Title = "Defensive Strategies", ChapterNumber = 2, Summary = "Defensive techniques", PageCount = 30, KeyTopics = "Man-to-man, Zone Defense, Rebounding" }
                });
            }

            context.Chapters.AddRange(chapters);
            await context.SaveChangesAsync();
        }

        private static async Task SeedRelationshipsAsync(AppDbContext context)
        {
            if (context.BookGearLinks.Any()) return;

            var soccerBall = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Soccer Ball");
            var soccerBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Soccer Training Manual");
            var basketballBall = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Basketball");
            var basketballBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Basketball Fundamentals");
            var tennisRacket = await context.SportsGears.FirstOrDefaultAsync(sg => sg.Name == "Tennis Racket");
            var tennisBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Tennis Strategy Guide");

            var relationships = new List<BookGearLink>();

            if (soccerBall != null && soccerBook != null)
            {
                relationships.Add(new BookGearLink
                {
                    BookId = soccerBook.Id,
                    SportsGearId = soccerBall.Id,
                    ChapterReference = "Chapter 1: Basic Skills",
                    Notes = "Essential for practicing basic soccer skills",
                    RelevanceScore = 9
                });
            }

            if (basketballBall != null && basketballBook != null)
            {
                relationships.Add(new BookGearLink
                {
                    BookId = basketballBook.Id,
                    SportsGearId = basketballBall.Id,
                    ChapterReference = "Chapter 1: Shooting Fundamentals",
                    Notes = "Required for shooting practice",
                    RelevanceScore = 10
                });
            }

            if (tennisRacket != null && tennisBook != null)
            {
                relationships.Add(new BookGearLink
                {
                    BookId = tennisBook.Id,
                    SportsGearId = tennisRacket.Id,
                    ChapterReference = "Chapter 1: Basic Techniques",
                    Notes = "Essential equipment for tennis practice",
                    RelevanceScore = 10
                });
            }

            context.BookGearLinks.AddRange(relationships);
            await context.SaveChangesAsync();
        }
    }
}

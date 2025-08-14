using Microsoft.EntityFrameworkCore;
using CombinedCMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CombinedCMS.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<IBookService, BookService>();

// Add Identity services
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Add SignInManager and RoleManager
builder.Services.AddScoped<SignInManager<IdentityUser>>();
builder.Services.AddScoped<RoleManager<IdentityRole>>();

// Configure Identity options
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});

// Add authentication
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

// Add static files middleware
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Initialize database with seed data
using (var scope = app.Services.CreateScope())
{
    try
    {
        await CombinedCMS.Data.DbInitializer.Initialize(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SportsGear> SportsGears { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookGearLink> BookGearLinks { get; set; }
    public DbSet<Sport> Sports { get; set; }
    public DbSet<Chapter> Chapters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BookGearLink configuration - now with Id as primary key
        modelBuilder.Entity<BookGearLink>()
            .HasKey(bg => bg.Id);

        modelBuilder.Entity<BookGearLink>()
            .HasOne(bg => bg.Book)
            .WithMany(b => b.GearLinks)
            .HasForeignKey(bg => bg.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BookGearLink>()
            .HasOne(bg => bg.SportsGear)
            .WithMany(sg => sg.BookLinks)
            .HasForeignKey(bg => bg.SportsGearId)
            .OnDelete(DeleteBehavior.Cascade);

        // Chapter configuration
        modelBuilder.Entity<Chapter>()
            .HasOne(c => c.Book)
            .WithMany(b => b.Chapters)
            .HasForeignKey(c => c.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-many relationships
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Sports)
            .WithMany(s => s.Books)
            .UsingEntity(j => j.ToTable("BookSports"));

        modelBuilder.Entity<SportsGear>()
            .HasMany(sg => sg.Sports)
            .WithMany(s => s.SportsGears)
            .UsingEntity(j => j.ToTable("SportsGearSports"));
    }
}



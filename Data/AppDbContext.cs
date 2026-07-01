using Microsoft.EntityFrameworkCore;
using StepUp.Models;

namespace StepUp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Classic Leather Sandal", Description = "Smooth genuine leather sandal with cushioned footbed for all-day comfort.", Price = 180.00m, ImageUrl = "/images/shoe1.jpg", Category = "Casual", Stock = 30 },
                new Product { Id = 2, Name = "Slide Pro", Description = "Easy slip-on slide sandal perfect for warm weather and beach outings.", Price = 120.00m, ImageUrl = "/images/shoe2.jpg", Category = "Slides", Stock = 45 },
                new Product { Id = 3, Name = "Executive Sandal", Description = "Smart formal sandal ideal for office and semi-formal occasions.", Price = 250.00m, ImageUrl = "/images/shoe3.jpg", Category = "Formal", Stock = 20 },
                new Product { Id = 4, Name = "Velcro Comfort", Description = "Adjustable velcro straps for a secure and customised fit.", Price = 150.00m, ImageUrl = "/images/shoe4.jpg", Category = "Casual", Stock = 35 },
                new Product { Id = 5, Name = "Suede Slide", Description = "Premium suede upper with a contoured sole for maximum comfort.", Price = 200.00m, ImageUrl = "/images/shoe5.jpg", Category = "Slides", Stock = 25 },
                new Product { Id = 6, Name = "Ankara Sandal", Description = "Culturally inspired sandal with vibrant Ankara fabric detailing.", Price = 175.00m, ImageUrl = "/images/shoe6.jpg", Category = "Traditional", Stock = 18 },
                new Product { Id = 7, Name = "Open Toe Derby", Description = "Sophisticated open-toe design for formal and corporate settings.", Price = 280.00m, ImageUrl = "/images/shoe7.jpg", Category = "Formal", Stock = 15 },
                new Product { Id = 8, Name = "Beach Walker", Description = "Waterproof sandal with non-slip sole, built for outdoor adventures.", Price = 135.00m, ImageUrl = "/images/shoe8.jpg", Category = "Outdoor", Stock = 40 },
                new Product { Id = 9, Name = "Kente Slipper", Description = "Handcrafted traditional slipper with Kente-inspired woven detailing.", Price = 160.00m, ImageUrl = "/images/shoe9.jpg", Category = "Traditional", Stock = 22 },
                new Product { Id = 10, Name = "Minimalist Strap", Description = "Thin-strap minimalist sandal for a clean, modern everyday look.", Price = 145.00m, ImageUrl = "/images/shoe10.jpg", Category = "Casual", Stock = 50 }
            );
        }
    }
}
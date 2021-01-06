using Microsoft.EntityFrameworkCore;

namespace WebApp1.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Tale> Tales { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(new Category { Id = 1, Name = "Sleeping", Description = "Slow and calming" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = 2, Name = "Eating", Description = "About food" });
            modelBuilder.Entity<Category>().HasData(new Category { Id = 3, Name = "Entertaining", Description = "With game design" });

            modelBuilder.Entity<Tale>().HasData(new Tale { Id = 1, Name = "Tale1", Price = 0.2M, ShortDescription = "tale 1 description", CategoryId = 1, ImageThumbnailUrl = "/Images/baby-alpaca-thumb.jpg", ImageUrl = "/Images/baby-alpaca.jpg" });
            modelBuilder.Entity<Tale>().HasData(new Tale { Id = 2, Name = "Tale2", Price = 1.3M, ShortDescription = "tale 2 description", CategoryId = 2, ImageThumbnailUrl = "/Images/chicken-thumb.jpg", ImageUrl = "/Images/chicken.jpg" });
            modelBuilder.Entity<Tale>().HasData(new Tale { Id = 3, Name = "Tale3", Price = 0.5M, ShortDescription = "tale 3 description", CategoryId = 2, ImageThumbnailUrl = "/Images/husky-puppy-thumb.jpg", ImageUrl = "/Images/husky-puppy.jpg" });
            modelBuilder.Entity<Tale>().HasData(new Tale { Id = 4, Name = "Tale4", Price = 1.9M, ShortDescription = "tale 4 description", CategoryId = 3, ImageThumbnailUrl = "/Images/spitz-puppy-thumb.jpg", ImageUrl = "/Images/spitz-puppy.jpg" });
        }
    }
}

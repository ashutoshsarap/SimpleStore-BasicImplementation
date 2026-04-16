using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SimpleStore.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Models.ProductEntity> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure the ProductEntity
            modelBuilder.Entity<Models.ProductEntity>().HasData(
                new Models.ProductEntity
                {
                    Id = 1,
                    Name = "Sample Product",
                    Description = "This is a sample product.",
                    Price = 9.99m,
                    StockQuantity = 100,
                    CreatedAt = new DateTime(2026, 01, 01),
                    UpdatedAt = new DateTime(2026, 02, 02),
                    IsDeleted = false
                },
                new Models.ProductEntity
                {
                    Id = 2,
                    Name = "Another Product",
                    Description = "This is another sample product.",
                    Price = 19.99m,
                    StockQuantity = 50,
                    CreatedAt = new DateTime(2026, 01,01),
                    UpdatedAt = new DateTime(2026, 02, 02),
                    IsDeleted = false
                }
            );
        }

    }
}

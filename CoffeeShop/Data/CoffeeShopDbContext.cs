using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data
{
    public class CoffeeShopDbContext : DbContext
    {
        public CoffeeShopDbContext(DbContextOptions<CoffeeShopDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Cà phê sữa", Price = 25000, Detail = "Cà phê sữa đá truyền thống", ImageUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93", IsTrendingProduct = true },
                new Product { Id = 2, Name = "Latte", Price = 30000, Detail = "Latte thơm béo", ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085", IsTrendingProduct = true },
                new Product { Id = 3, Name = "Espresso", Price = 28000, Detail = "Espresso đậm vị", ImageUrl = "https://images.unsplash.com/photo-1511920170033-f8396924c348", IsTrendingProduct = true },
                new Product { Id = 4, Name = "Cappuccino", Price = 35000, Detail = "Cappuccino Ý", ImageUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735", IsTrendingProduct = true },
                new Product { Id = 5, Name = "Mocha", Price = 32000, Detail = "Mocha chocolate", ImageUrl = "https://images.unsplash.com/photo-1509785307050-d4066910ec1e", IsTrendingProduct = true },
                new Product { Id = 6, Name = "Americano", Price = 26000, Detail = "Americano nóng", ImageUrl = "https://images.unsplash.com/photo-1497636577773-f1231844b336", IsTrendingProduct = true },
                new Product { Id = 7, Name = "Bạc Xỉu", Price = 29000, Detail = "Bạc xỉu thơm ngon", ImageUrl = "https://images.unsplash.com/photo-1523942839745-7848d9c7d3b6", IsTrendingProduct = true },
                new Product { Id = 8, Name = "Cold Brew", Price = 40000, Detail = "Cold Brew mát lạnh", ImageUrl = "https://images.unsplash.com/photo-1517701604599-bb29b565090c", IsTrendingProduct = true },
                new Product { Id = 9, Name = "Caramel Macchiato", Price = 45000, Detail = "Macchiato caramel", ImageUrl = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd", IsTrendingProduct = true },
                new Product { Id = 10, Name = "Matcha Latte", Price = 38000, Detail = "Matcha Latte Nhật Bản", ImageUrl = "https://images.unsplash.com/photo-1515823064-d6e0c04616a7", IsTrendingProduct = true }
            );

        }
    }
}
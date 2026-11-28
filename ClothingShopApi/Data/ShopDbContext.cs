using Microsoft.EntityFrameworkCore;
using ClothingShopApi.Models;

namespace ClothingShopApi.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Clothing> Clothes => Set<Clothing>();
    public DbSet<ClothingSize> ClothingSizes => Set<ClothingSize>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Login = "manager",
                PasswordHash = "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9",
                PhoneNumber = "89991112233",
                DeliveryAddress = "Офис",
                Role = UserRole.Manager
            }
        );

        modelBuilder.Entity<Clothing>().HasData(
            new Clothing { Id = 1, Name = "Черная оверсайз футболка", Price = 2490m, Description = "100% хлопок, плотность 240г/м", ClothingType = "Футболка", IsAvailable = true, PurchaseCount = 12 },
            new Clothing { Id = 2, Name = "Белая базовая футболка", Price = 1790m, Description = "Классический прямой крой", ClothingType = "Футболка", IsAvailable = true, PurchaseCount = 35 }
        );

        modelBuilder.Entity<ClothingSize>().HasData(
            new ClothingSize { Id = 1, ClothingId = 1, LetterSize = "M", NumericSize = 48, AvailableQuantity = 10 },
            new ClothingSize { Id = 2, ClothingId = 1, LetterSize = "L", NumericSize = 50, AvailableQuantity = 5 },
            new ClothingSize { Id = 3, ClothingId = 2, LetterSize = "S", NumericSize = 46, AvailableQuantity = 15 }
        );
    }
}
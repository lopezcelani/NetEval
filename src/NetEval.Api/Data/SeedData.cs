using NetEval.Api.Models;

namespace NetEval.Api.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Products.Any())
            return;

        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "French Door Refrigerator",
                Price = -1299.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-30)
            },
            new Product
            {
                Id = 2,
                Name = "",
                Price = 29.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-25)
            },
            new Product
            {
                Id = 3,
                Name = "Stainless Steel Toaster",
                Price = 0.00m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-20)
            },
            new Product
            {
                Id = 4,
                Name = "Cordless Hand Vacuum",
                Price = 9999999.00m,
                Category = Category.LivingRoom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-15)
            },
            new Product
            {
                Id = 5,
                Name = "Countertop Microwave Oven",
                Price = 149.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-10)
            },
            new Product
            {
                Id = 6,
                Name = "Programmable Coffee Maker",
                Price = 89.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-9)
            },
            new Product
            {
                Id = 7,
                Name = "Robot Vacuum Cleaner",
                Price = 299.99m,
                Category = Category.LivingRoom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-8)
            },
            new Product
            {
                Id = 8,
                Name = "Tower Fan",
                Price = 59.99m,
                Category = Category.LivingRoom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-7)
            },
            new Product
            {
                Id = 9,
                Name = "Space Heater",
                Price = 79.99m,
                Category = Category.LivingRoom,
                IsAvailable = false,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-6)
            },
            new Product
            {
                Id = 10,
                Name = "Queen Memory Foam Mattress",
                Price = 399.99m,
                Category = Category.Bedroom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-5)
            },
            new Product
            {
                Id = 11,
                Name = "Blackout Curtain Set",
                Price = 44.99m,
                Category = Category.Bedroom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-4)
            },
            new Product
            {
                Id = 12,
                Name = "Electric Blanket",
                Price = 69.99m,
                Category = Category.Bedroom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-3)
            },
            new Product
            {
                Id = 13,
                Name = "Handheld Steam Iron",
                Price = 39.99m,
                Category = Category.Laundry,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-2)
            },
            new Product
            {
                Id = 14,
                Name = "Electric Kettle",
                Price = 34.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-1)
            },
            new Product
            {
                Id = 15,
                Name = "Blender with Glass Jar",
                Price = 54.99m,
                Category = Category.Kitchen,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Product
            {
                Id = 16,
                Name = "Bath Towel Set",
                Price = 39.99m,
                Category = Category.Bathroom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-10)
            },
            new Product
            {
                Id = 17,
                Name = "Electric Toothbrush",
                Price = 49.99m,
                Category = Category.Bathroom,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-9)
            },
            new Product
            {
                Id = 18,
                Name = "Hair Dryer",
                Price = 29.99m,
                Category = Category.Bathroom,
                IsAvailable = false,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-8)
            },
            new Product
            {
                Id = 19,
                Name = "Washing Machine",
                Price = 649.99m,
                Category = Category.Laundry,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-7)
            },
            new Product
            {
                Id = 20,
                Name = "Clothes Dryer",
                Price = 599.99m,
                Category = Category.Laundry,
                IsAvailable = true,
                CreatedAt = DateTimeOffset.UtcNow.AddDays(-6)
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}

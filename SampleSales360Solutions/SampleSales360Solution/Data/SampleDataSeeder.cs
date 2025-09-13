using SampleSales360Solution.Entities;

namespace SampleSales360Solution.Data
{
    /// <summary>
    /// Sample data seeder for testing stored procedures and API endpoints
    /// </summary>
    public static class SampleDataSeeder
    {
        public static async Task SeedDataAsync(AppDbContext context)
        {
            if (context.Brands.Any())
            {
                return; // Data already seeded
            }

            // Create sample brands
            var brands = new[]
            {
                new Brand
                {
                    Name = "TechCorp",
                    Description = "Leading technology solutions provider",
                    Country = "USA",
                    Website = "https://techcorp.com",
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Brand
                {
                    Name = "InnovateLabs",
                    Description = "Innovation and research laboratory",
                    Country = "Germany",
                    Website = "https://innovatelabs.de",
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Brand
                {
                    Name = "GlobalTech",
                    Description = "Global technology solutions",
                    Country = "Japan",
                    Website = "https://globaltech.jp",
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                }
            };

            context.Brands.AddRange(brands);
            await context.SaveChangesAsync();

            // Create sample sub-brands
            var subBrands = new[]
            {
                new SubBrand
                {
                    Name = "Gaming Series",
                    Description = "High-performance gaming products",
                    Category = "Gaming",
                    BrandId = brands[0].Id, // TechCorp
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new SubBrand
                {
                    Name = "Professional Line",
                    Description = "Business and professional solutions",
                    Category = "Business",
                    BrandId = brands[0].Id, // TechCorp
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new SubBrand
                {
                    Name = "Smart Home",
                    Description = "Connected home automation products",
                    Category = "Home Automation",
                    BrandId = brands[1].Id, // InnovateLabs
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                }
            };

            context.SubBrands.AddRange(subBrands);
            await context.SaveChangesAsync();

            // Create sample products
            var products = new[]
            {
                new Product
                {
                    Name = "Gaming Laptop Pro X1",
                    Description = "Ultimate gaming laptop with RTX 4080 graphics",
                    Price = 2499.99m,
                    Stock = 25,
                    Category = "Electronics",
                    BrandId = brands[0].Id, // TechCorp
                    SubBrandId = subBrands[0].Id, // Gaming Series
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Professional Workstation Z9",
                    Description = "High-performance workstation for professionals",
                    Price = 3299.99m,
                    Stock = 15,
                    Category = "Electronics",
                    BrandId = brands[0].Id, // TechCorp
                    SubBrandId = subBrands[1].Id, // Professional Line
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Smart Home Hub",
                    Description = "Central control hub for smart home devices",
                    Price = 299.99m,
                    Stock = 50,
                    Category = "Home Automation",
                    BrandId = brands[1].Id, // InnovateLabs
                    SubBrandId = subBrands[2].Id, // Smart Home
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Wireless Security Camera",
                    Description = "4K wireless security camera with night vision",
                    Price = 199.99m,
                    Stock = 100,
                    Category = "Security",
                    BrandId = brands[1].Id, // InnovateLabs
                    SubBrandId = subBrands[2].Id, // Smart Home
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Enterprise Server Rack",
                    Description = "High-density enterprise server solution",
                    Price = 8999.99m,
                    Stock = 5,
                    Category = "Enterprise",
                    BrandId = brands[2].Id, // GlobalTech
                    SubBrandId = null, // No sub-brand
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Mobile Development Kit",
                    Description = "Complete mobile app development toolkit",
                    Price = 499.99m,
                    Stock = 30,
                    Category = "Software",
                    BrandId = brands[2].Id, // GlobalTech
                    SubBrandId = null, // No sub-brand
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Gaming Mouse Elite",
                    Description = "Professional gaming mouse with RGB lighting",
                    Price = 79.99m,
                    Stock = 200,
                    Category = "Gaming Accessories",
                    BrandId = brands[0].Id, // TechCorp
                    SubBrandId = subBrands[0].Id, // Gaming Series
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                },
                new Product
                {
                    Name = "Smart Thermostat Pro",
                    Description = "AI-powered smart thermostat with learning capabilities",
                    Price = 249.99m,
                    Stock = 75,
                    Category = "Home Automation",
                    BrandId = brands[1].Id, // InnovateLabs
                    SubBrandId = subBrands[2].Id, // Smart Home
                    IsActive = true,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System"
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            Console.WriteLine($"? Sample data seeded successfully!");
            Console.WriteLine($"   - {brands.Length} brands created");
            Console.WriteLine($"   - {subBrands.Length} sub-brands created");
            Console.WriteLine($"   - {products.Length} products created");
        }
    }
}
using KoraPc.Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using KoraPc.Web.Models;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace KoraPc.Web.Data.Seed;

public class DatabaseSeeder
{
    public static async Task SeedAsync(KoraDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var catalogSeedPath =  Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "Catalog.json");
        var catalogSeedJson = await File.ReadAllTextAsync(catalogSeedPath);
        var catalogSeed = JsonSerializer.Deserialize<CatalogSeed>(catalogSeedJson, options );

        //var PhotoPath = Path.Combine(AppContext.BaseDirectory,"wwwroot","images", "products");

        if (catalogSeed == null)
        {
            return;
        }


        var categories = catalogSeed.Categories// map seed data to entities 
            .Select(c => new Category
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder,
                Icon = c.Icon
            })
            .ToList();
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        var products = new List<Product>();
        var now = DateTime.UtcNow;
        

        foreach (var seed in catalogSeed.Products)
        {
            byte[]? photoBytes = null;
            string? photoContentType = null;    
            

            if (!string.IsNullOrWhiteSpace(seed.PhotoFile))
            {
                var PhotoPath = Path.Combine(AppContext.BaseDirectory, "wwwroot","images", "products",seed.PhotoFile);
                if (File.Exists(PhotoPath))
                {
                    photoBytes = await File.ReadAllBytesAsync(PhotoPath);
                }

                var extension = Path.GetExtension(PhotoPath).ToLowerInvariant();                
                photoContentType = extension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => null
               };

                products.Add(new Product
                {
                    Id = seed.Id,
                    CategoryId = seed.CategoryId,
                    Name = seed.Name,
                    Price = seed.Price,
                    Brand = seed.Brand,
                    Description = seed.Description,
                    InStock = seed.InStock,
                    PhotoBytes = photoBytes,
                    PhotoContentType = photoContentType,
                    CreatedAt = now,
                    UpdatedAt = now,

                    Socket = seed.Socket,
                    MemoryType = seed.MemoryType,
                    FormFactor = seed.FormFactor,
                    StorageType = seed.StorageType,

                    Wattage = seed.Wattage,
                    RecommendedPsuWattage = seed.RecommendedPsuWattage,
                    PowerRequirement = seed.PowerRequirement,

                    SupportedSockets = seed.SupportedSockets ?? new List<string>(),
                    SupportedFormFactors = seed.SupportedFormFactors ?? new List<string>()
                });   
            }
        }
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

    
    }
}   

public class CatalogSeed
{
    public List<CategorySeed> Categories { get; set; } =  [];
    public List<ProductSeed> Products { get; set; } = [];

}

public class CategorySeed
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Icon { get; set; } = string.Empty;
}

public class ProductSeed
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Brand { get; set; } = "";
    public string Description { get; set; } = "";
    public bool InStock { get; set; }
    public string? PhotoFile { get; set; }

    public string? Socket { get; set; }
    public string? MemoryType { get; set; }
    public string? FormFactor { get; set; }
    public string? StorageType { get; set; }

    public int? Wattage { get; set; }
    public int? RecommendedPsuWattage { get; set; }
    public int? PowerRequirement { get; set; }

    public List<string> SupportedSockets { get; set; } = [];
    public List<string> SupportedFormFactors { get; set; } = [];
}


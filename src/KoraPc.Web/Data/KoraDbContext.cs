using KoraPc.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace KoraPc.Web.Data;

public class KoraDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Build> Builds => Set<Build>();
    public DbSet<BuildItem> BuildItems => Set<BuildItem>();
    public KoraDbContext(DbContextOptions<KoraDbContext> options) : base(options)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)// configures table structure and constraints; called by EF at migration/query time
    {
        modelBuilder.Entity<BuildItem>()// unique index on (BuildId, CategoryId): one product per category per build
            .HasIndex(item => new { item.BuildId, item.CategoryId })// index on (BuildId, CategoryId) speeds up lookups
            .IsUnique();// uniqueness guarantees no duplicate category entries per build
        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(12, 2);// money precision/scale for Price (matches numeric(12,2)) 

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Build)
            .WithMany(build => build.Items)
            .HasForeignKey(item => item.BuildId)
            .OnDelete(DeleteBehavior.Cascade);// deleting a build also deletes its items 

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Category)
            .WithMany()
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
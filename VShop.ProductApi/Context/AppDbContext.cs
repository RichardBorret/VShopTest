using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using VShop.ProductApi.Models;

namespace VShop.ProductApi.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        //category
        mb.Entity<Category>().HasKey(c => c.Id);
        mb.Entity<Category>().Property(c => c.Name)
            .HasMaxLength(100).IsRequired();

        //product

        mb.Entity<Product>().HasKey(p => p.Id);
        mb.Entity<Product>().Property(p => p.Name).HasMaxLength(100).IsRequired();
        mb.Entity<Product>().Property(p => p.Description).HasMaxLength(255).IsRequired();
        mb.Entity<Product>().Property(p => p.ImageUrl).HasMaxLength(255).IsRequired();
        mb.Entity<Product>().Property(p => p.Price).HasPrecision(12, 2);
        mb.Entity<Category>().HasMany(g => g.Products).WithOne(p => p.Category).IsRequired().OnDelete(DeleteBehavior.Cascade);



        mb.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "School supplies",
            },
            new Category
            {
                Id = 2,
                Name = "accessories",
            });
    }

}

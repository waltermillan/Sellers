using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Buyer> Buyers { get; set; }
    public DbSet<SaleHistoric> SalesHistoric { get; set; }
    public DbSet<SaleProcessed> SalesProcessed { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<User> Users { get; set; }

    // Constructor with parameters (used at runtime)
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Constructor without parameters (used at design time)
    public ApplicationDbContext()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(9, 2);
        modelBuilder.Entity<Sale>().Property(s => s.Amount).HasPrecision(12, 2);
        modelBuilder.Entity<SaleProcessed>().Property(s => s.Amount).HasPrecision(12, 2);
    }
}

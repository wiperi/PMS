using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using PMS.Models.Entities;

namespace PMS.DataAccess;

public class PmsDbContext : DbContext
{
    public PmsDbContext(DbContextOptions<PmsDbContext> options) : base(options)
    {
    }

    public DbSet<PaintProduct> PaintProducts { get; set; }
    public DbSet<PaintProductStock> PaintProductStocks { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<PaintBrand> PaintBrands { get; set; }
    public DbSet<PaintSeries> PaintSeries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PaintProduct>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.PricePerLitre)
                .IsRequired()
                .HasPrecision(10, 2);

            entity.Property(e => e.Color)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.GlossLevel)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.BaseType)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.Size)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Stock)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(e => e.PaintProductStocks)
                .WithOne(s => s.PaintProduct)
                .HasForeignKey(e => e.PaintProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PaintProductStock>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.StockQuantity)
                .IsRequired();

            entity.Property(e => e.LastUpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(e => e.PhoneNumber)
                .IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(100);
            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.Address)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.DuluxAccountInfo)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.TotalPrice)
                .IsRequired()
                .HasPrecision(10, 2);

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.OrderReference)
                .IsRequired()
                .HasMaxLength(50);
            entity.HasIndex(e => e.OrderReference)
                .IsUnique();

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Customer)
                .WithMany(e => e.Orders)
                .HasForeignKey(e => e.CustomerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.PaintProducts)
                .WithMany(e => e.Orders);
        });

        modelBuilder.Entity<PaintBrand>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(e => e.PaintSeries)
                .WithOne(e => e.Brand)
                .HasForeignKey(e => e.BrandId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PaintSeries>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
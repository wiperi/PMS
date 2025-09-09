using Microsoft.EntityFrameworkCore;
using PMS.Models.Entities;

namespace PMS.DataAccess;

public class PmsDbContext : DbContext
{
    public PmsDbContext(DbContextOptions<PmsDbContext> options) : base(options)
    {
    }

    public DbSet<PaintProduct> PaintProducts { get; set; }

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
            
            entity.Property(e => e.CategoryId)
                .IsRequired();
            
            entity.Property(e => e.SeriesId)
                .IsRequired();
            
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
        });
    }
}
using Microsoft.EntityFrameworkCore;

namespace web_api_license.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<MiningLicense> MiningLicenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MiningLicense>(entity =>
        {
            entity.ToTable("MiningLicenses");
                
            entity.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.AreaName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Owner).HasMaxLength(150);
            entity.Property(e => e.Region).HasMaxLength(100);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.Comments).HasMaxLength(500);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.ContactEmail).HasMaxLength(100);
            entity.Property(e => e.ContactRepresentative).HasMaxLength(150);
            
            entity.Property(e => e.Cost).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Area).HasColumnType("decimal(18,3)");
                
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.MineralType).HasConversion<string>();
            entity.Property(e => e.UsageType).HasConversion<string>();
                
            entity.HasIndex(e => e.LicenseNumber).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Region);
            entity.HasIndex(e => e.ExpiryDate);
        });
    }
}
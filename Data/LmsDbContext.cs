using Microsoft.EntityFrameworkCore;
using MyCodexLms.Models;

namespace MyCodexLms.Data;

public class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<VehicleInspection> VehicleInspections => Set<VehicleInspection>();
    public DbSet<InspectionItemTemplate> InspectionItemTemplates => Set<InspectionItemTemplate>();
    public DbSet<InspectionItemResult> InspectionItemResults => Set<InspectionItemResult>();
    public DbSet<InspectionShareLink> InspectionShareLinks => Set<InspectionShareLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shop>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<VehicleInspection>().HasIndex(x => new { x.ShopId, x.PlateNumber, x.CreatedAtUtc });
        modelBuilder.Entity<InspectionShareLink>().HasIndex(x => x.Token).IsUnique();

        modelBuilder.Entity<InspectionItemResult>()
            .HasOne(x => x.VehicleInspection)
            .WithMany(x => x.ItemResults)
            .HasForeignKey(x => x.VehicleInspectionId);
    }
}

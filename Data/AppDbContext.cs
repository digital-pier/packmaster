using Microsoft.EntityFrameworkCore;
using PackMaster.Models;

namespace PackMaster.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<RentalTruck> RentalTrucks => Set<RentalTruck>();
    public DbSet<VehicleBed> VehicleBeds => Set<VehicleBed>();
    public DbSet<CargoVehicle> CargoVehicles => Set<CargoVehicle>();
    public DbSet<ItemCatalog> ItemCatalog => Set<ItemCatalog>();
    public DbSet<PackSession> PackSessions => Set<PackSession>();
    public DbSet<SessionItem> SessionItems => Set<SessionItem>();
    public DbSet<PackingPlan> PackingPlans => Set<PackingPlan>();
    public DbSet<UserCorrection> UserCorrections => Set<UserCorrection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RentalTruck>().ToTable("rental_trucks");
        modelBuilder.Entity<VehicleBed>().ToTable("vehicle_beds");
        modelBuilder.Entity<CargoVehicle>().ToTable("cargo_vehicles");
        modelBuilder.Entity<ItemCatalog>().ToTable("item_catalog")
            .Property(i => i.Aliases).HasColumnType("text[]");
        modelBuilder.Entity<PackSession>().ToTable("pack_sessions")
            .HasMany(s => s.Items).WithOne(i => i.Session).HasForeignKey(i => i.SessionId);
        modelBuilder.Entity<PackSession>()
            .HasOne(s => s.Plan).WithOne(p => p.Session).HasForeignKey<PackingPlan>(p => p.SessionId);
        modelBuilder.Entity<SessionItem>().ToTable("session_items")
            .Property(i => i.Flags).HasColumnType("text[]");
        modelBuilder.Entity<PackingPlan>().ToTable("packing_plans")
            .Property(p => p.Warnings).HasColumnType("text[]");
        modelBuilder.Entity<UserCorrection>().ToTable("user_corrections");
    }
}

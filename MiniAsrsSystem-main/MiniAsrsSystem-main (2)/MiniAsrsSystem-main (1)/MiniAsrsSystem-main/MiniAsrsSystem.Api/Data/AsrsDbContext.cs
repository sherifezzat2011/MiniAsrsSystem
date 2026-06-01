using Microsoft.EntityFrameworkCore;
using MiniAsrsSystem.Api.Entities;

namespace MiniAsrsSystem.Api.Data;

public sealed class AsrsDbContext(DbContextOptions<AsrsDbContext> options) : DbContext(options)
{
    public DbSet<StorageSlot> StorageSlots => Set<StorageSlot>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OperationHistory> OperationHistories => Set<OperationHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StorageSlot>(entity =>
        {
            entity.HasIndex(slot => slot.SlotNumber).IsUnique();
            entity.Property(slot => slot.ProductQrCode).HasMaxLength(100);
            entity.Property(slot => slot.ProductName).HasMaxLength(200);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(product => product.QrCode).IsUnique();
            entity.Property(product => product.QrCode).HasMaxLength(100);
            entity.Property(product => product.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<OperationHistory>(entity =>
        {
            entity.Property(history => history.Action).HasMaxLength(50);
            entity.Property(history => history.ProductQrCode).HasMaxLength(100);
            entity.Property(history => history.ProductName).HasMaxLength(200);
            entity.Property(history => history.Status).HasMaxLength(50);
            entity.Property(history => history.Message).HasMaxLength(500);
        });
    }
}

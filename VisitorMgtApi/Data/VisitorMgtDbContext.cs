using Microsoft.EntityFrameworkCore;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Data;

public sealed class VisitorMgtDbContext : DbContext
{
    public VisitorMgtDbContext(DbContextOptions<VisitorMgtDbContext> options) : base(options)
    {
    }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Resident> Residents => Set<Resident>();
    public DbSet<VisitorRecord> Visitors => Set<VisitorRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Username);

            entity.Property(x => x.Username).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasConversion<int>().IsRequired();
        });

        modelBuilder.Entity<Resident>(entity =>
        {
            entity.ToTable("residents");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.BuildingNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.MobileNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<VisitorRecord>(entity =>
        {
            entity.ToTable("visitors");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ContactNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Purpose).HasMaxLength(200).IsRequired();

            entity.Property(x => x.ResidentName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ResidentMobileNumber).HasMaxLength(30);

            entity.Property(x => x.RoomNumber).HasMaxLength(50).IsRequired();

            entity.Property(x => x.IdType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.IdNumber).HasMaxLength(100).IsRequired();

            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.Property(x => x.ImageUrl).HasMaxLength(2000);

            entity.Property(x => x.Status).HasConversion<int>().IsRequired();

            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();
            entity.Property(x => x.ExpiresAt).IsRequired();

            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.ExpiresAt);
        });
    }
}


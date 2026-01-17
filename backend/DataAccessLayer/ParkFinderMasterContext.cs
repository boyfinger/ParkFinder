using System;
using System.Collections.Generic;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer;

public partial class ParkFinderMasterContext : DbContext
{
    public ParkFinderMasterContext()
    {
    }

    public ParkFinderMasterContext(DbContextOptions<ParkFinderMasterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<ParkingLot> ParkingLots { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Feature> Features { get; set; }

    public virtual DbSet<ParkingLotFeature> ParkingLotFeatures { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__Bookings__73951AEDCDC1B83B");

            entity.Property(e => e.BookingId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Reserved");

            entity.HasOne(d => d.Customer).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Bookings__Custom__46E78A0C");

            entity.HasOne(d => d.ParkingLot).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.ParkingLotId)
                .HasConstraintName("FK__Bookings__Parkin__47DBAE45");
        });

        modelBuilder.Entity<ParkingLot>(entity =>
        {
            entity.HasKey(e => e.ParkingLotId).HasName("PK__ParkingL__6F271E89B58BDED8");

            entity.Property(e => e.ParkingLotId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PricePerHour).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Utilities).HasMaxLength(255);

            entity.HasOne(d => d.Provider).WithMany(p => p.ParkingLots)
                .HasForeignKey(d => d.ProviderId)
                .HasConstraintName("FK__ParkingLo__Provi__3B75D760");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79CE99ADD835");

            entity.Property(e => e.ReviewId).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Customer).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Reviews__Custome__412EB0B6");

            entity.HasOne(d => d.ParkingLot).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ParkingLotId)
                .HasConstraintName("FK__Reviews__Parking__4222D4EF");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CD9D687F9");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.LoginMethod).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.ThirdPartyUserId).HasMaxLength(100);
        });

        modelBuilder.Entity<Feature>(entity =>
        {
            entity.HasKey(e => e.FeatureId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<ParkingLotFeature>(entity =>
        {
            entity.HasKey(e => new { e.ParkingLotId, e.FeatureId }).HasName("PK__ParkingLotFeatures__C0C0C0C0C0C0C0C0");
            
            //entity.HasOne(d => d.ParkingLot).WithMany(p => p.ParkingLotFeatures)
            //    .HasForeignKey(d => d.ParkingLotId)
            //    .HasConstraintName("FK__ParkingLotFeatures__ParkingLotId")
            //    .OnDelete(DeleteBehavior.Cascade);

            //entity.HasOne(d => d.Feature).WithMany(p => p.ParkingLotFeatures)
            //    .HasForeignKey(d => d.FeatureId)
            //    .HasConstraintName("FK__ParkingLotFeatures__FeatureId")
            //    .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

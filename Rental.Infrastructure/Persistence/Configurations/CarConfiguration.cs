using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rental.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Infrastructure.Persistence.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.ToTable("Cars");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Brand)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Model)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.PlateNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.Color)
                .HasMaxLength(50);

            builder.Property(c => c.DailyPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(c => c.WeeklyPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.MonthlyPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.DepositAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.MainImage)
                .HasMaxLength(500);

            builder.Property(c => c.Description)
                .HasMaxLength(2000);

            builder.Property(c => c.LicenseType)
                .HasMaxLength(10);

            // Indexes
            builder.HasIndex(c => c.PlateNumber).IsUnique();
            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => c.CategoryId);
            builder.HasIndex(c => c.IsAvailable);
            builder.HasIndex(c => c.IsFeatured);

            // Relationships
            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Images)
                .WithOne(i => i.Car)
                .HasForeignKey(i => i.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Reservations)
                .WithOne(r => r.Car)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Reviews)
                .WithOne(r => r.Car)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            // Query Filter for soft delete
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}

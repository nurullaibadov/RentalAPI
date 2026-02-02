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
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.ReservationNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(r => r.DailyRate)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.DiscountAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.ExtraCharges)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.FinalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.PaidAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.SpecialRequests)
                .HasMaxLength(1000);

            builder.Property(r => r.Notes)
                .HasMaxLength(1000);

            builder.Property(r => r.DeliveryAddress)
                .HasMaxLength(500);

            builder.Property(r => r.CancellationReason)
                .HasMaxLength(500);

            // Indexes
            builder.HasIndex(r => r.ReservationNumber).IsUnique();
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.PaymentStatus);
            builder.HasIndex(r => r.CarId);
            builder.HasIndex(r => r.CustomerId);
            builder.HasIndex(r => r.PickupDate);
            builder.HasIndex(r => r.CreatedAt);

            // Relationships
            builder.HasOne(r => r.Car)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Customer)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.PickupLocation)
                .WithMany(l => l.PickupReservations)
                .HasForeignKey(r => r.PickupLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.DropOffLocation)
                .WithMany(l => l.DropOffReservations)
                .HasForeignKey(r => r.DropOffLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Query Filter
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}

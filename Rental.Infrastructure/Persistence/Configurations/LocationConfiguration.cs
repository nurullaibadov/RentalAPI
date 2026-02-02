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
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.ToTable("Locations");

            builder.HasKey(l => l.Id);

            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(l => l.Address)
                .HasMaxLength(500);

            builder.Property(l => l.City)
                .HasMaxLength(100);

            builder.Property(l => l.Code)
                .HasMaxLength(10);

            builder.Property(l => l.Phone)
                .HasMaxLength(20);

            builder.Property(l => l.WorkingHours)
                .HasMaxLength(200);

            builder.Property(l => l.Latitude)
                .HasColumnType("decimal(10,7)");

            builder.Property(l => l.Longitude)
                .HasColumnType("decimal(10,7)");

            // Indexes
            builder.HasIndex(l => l.Code);
            builder.HasIndex(l => l.IsActive);
            builder.HasIndex(l => l.IsAirport);

            // Query Filter
            builder.HasQueryFilter(l => !l.IsDeleted);
        }
    }
}

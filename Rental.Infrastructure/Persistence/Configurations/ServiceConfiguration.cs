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
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.ToTable("Services");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.Description)
                .HasMaxLength(1000);

            builder.Property(s => s.Icon)
                .HasMaxLength(500);

            builder.Property(s => s.Image)
                .HasMaxLength(500);

            builder.Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

            // Indexes
            builder.HasIndex(s => s.IsActive);
            builder.HasIndex(s => s.DisplayOrder);

            // Query Filter
            builder.HasQueryFilter(s => !s.IsDeleted);
        }
    }
}

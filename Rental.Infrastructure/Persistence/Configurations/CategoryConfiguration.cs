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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Slug)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.Property(c => c.Icon)
                .HasMaxLength(500);

            builder.Property(c => c.PriceFrom)
                .HasColumnType("decimal(18,2)");

            // Indexes
            builder.HasIndex(c => c.Slug).IsUnique();
            builder.HasIndex(c => c.IsActive);
            builder.HasIndex(c => c.DisplayOrder);

            // Query Filter
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}

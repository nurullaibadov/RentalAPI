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
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.CustomerName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.CustomerTitle)
                .HasMaxLength(100);

            builder.Property(r => r.CustomerImage)
                .HasMaxLength(500);

            builder.Property(r => r.Comment)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(r => r.Rating)
                .IsRequired();

            // Indexes
            builder.HasIndex(r => r.IsApproved);
            builder.HasIndex(r => r.IsFeatured);
            builder.HasIndex(r => r.CarId);
            builder.HasIndex(r => r.Rating);

            // Relationships
            builder.HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Query Filter
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}

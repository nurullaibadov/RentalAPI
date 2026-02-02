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
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.Description)
                .HasMaxLength(200);

            // Indexes
            builder.HasIndex(r => r.Name).IsUnique();

            // Seed Data
            builder.HasData(
                new Role { Id = 1, Name = "Admin", Description = "Administrator", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Role { Id = 2, Name = "Manager", Description = "Manager", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Role { Id = 3, Name = "Staff", Description = "Staff Member", IsActive = true, CreatedAt = DateTime.UtcNow }
            );

            // Query Filter
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}

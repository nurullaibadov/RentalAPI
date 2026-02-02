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
    public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.ToTable("TeamMembers");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.FullName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Position)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Image)
                .HasMaxLength(500);

            builder.Property(t => t.Bio)
                .HasMaxLength(1000);

            builder.Property(t => t.Email)
                .HasMaxLength(200);

            builder.Property(t => t.Phone)
                .HasMaxLength(20);

            builder.Property(t => t.FacebookUrl)
                .HasMaxLength(300);

            builder.Property(t => t.TwitterUrl)
                .HasMaxLength(300);

            builder.Property(t => t.LinkedInUrl)
                .HasMaxLength(300);

            builder.Property(t => t.InstagramUrl)
                .HasMaxLength(300);

            // Indexes
            builder.HasIndex(t => t.IsActive);
            builder.HasIndex(t => t.DisplayOrder);

            // Query Filter
            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}

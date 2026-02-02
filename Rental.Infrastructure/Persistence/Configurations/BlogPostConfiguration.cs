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
    public class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
    {
        public void Configure(EntityTypeBuilder<BlogPost> builder)
        {
            builder.ToTable("BlogPosts");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(b => b.Slug)
                .IsRequired()
                .HasMaxLength(350);

            builder.Property(b => b.ShortDescription)
                .HasMaxLength(500);

            builder.Property(b => b.Content)
                .IsRequired();

            builder.Property(b => b.FeaturedImage)
                .HasMaxLength(500);

            builder.Property(b => b.Author)
                .HasMaxLength(100);

            builder.Property(b => b.MetaTitle)
                .HasMaxLength(150);

            builder.Property(b => b.MetaDescription)
                .HasMaxLength(300);

            builder.Property(b => b.MetaKeywords)
                .HasMaxLength(500);

            // Indexes
            builder.HasIndex(b => b.Slug).IsUnique();
            builder.HasIndex(b => b.IsPublished);
            builder.HasIndex(b => b.PublishedAt);

            // Query Filter
            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }
}

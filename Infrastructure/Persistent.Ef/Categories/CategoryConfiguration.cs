using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Categories
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories","dbo");

            builder.HasIndex(x=>x.Slug).IsUnique();
            builder.Property(x => x.Slug)
                .HasMaxLength(50);

            builder.Property(x => x.Title)
                    .HasMaxLength(50);

            builder.HasMany(x => x.Childs)
                .WithOne()
                .HasForeignKey(x => x.ParentId);
        }
    }
}

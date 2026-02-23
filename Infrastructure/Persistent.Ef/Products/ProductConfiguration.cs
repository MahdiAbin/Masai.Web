using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.ProductAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Products
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", "product");

            builder.HasIndex(x => x.Slug).IsUnique();

            builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);
            builder.Property(b => b.Description)
                .IsRequired();

            builder.Property(b => b.ImageName)
                .IsRequired()
                .HasMaxLength(110);

            builder.Property(b => b.Slug)
                .IsRequired()
                .IsUnicode(false);



            builder.OwnsMany(x => x.images, options =>
            {
                options.ToTable("Images", "product");
                options.Property(x => x.ImageName)
                .HasMaxLength(100);
            });

            builder.OwnsMany(x => x.Specifications, options =>
            {
                options.ToTable("Specifications", "product");
                options.Property(x=>x.Key)
                .IsRequired()
                .HasMaxLength(70);
                options.Property(x => x.Value)
                .IsRequired()
                .HasMaxLength(150);
            });
        }
    }
}

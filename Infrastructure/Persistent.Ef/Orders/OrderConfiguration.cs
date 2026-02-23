using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.OrderAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", "order");

            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.UserId);

            builder.OwnsMany(x => x.Items, option =>
            {
                option.ToTable("Items", "order");
                option.HasKey(x => x.Id);

                option.HasIndex(x => x.OrderId);
                option.HasIndex(x => x.ProductId);
            });
            builder.OwnsOne(x => x.Address, option =>
            {
                option.ToTable("Addresses", "order");
                option.HasKey(x => x.Id);
                option.HasIndex(x => x.OrderId);

                option.Property(b => b.Shire)
               .IsRequired().HasMaxLength(100);

                option.Property(b => b.City)
                    .IsRequired().HasMaxLength(100);

                option.Property(b => b.Name)
                    .IsRequired().HasMaxLength(50);

                option.Property(b => b.Family)
                    .IsRequired().HasMaxLength(50);

                option.Property(b => b.PhoneNumber)
                    .IsRequired().HasMaxLength(12);

                option.Property(b => b.NationalCode)
                    .IsRequired().HasMaxLength(10);

                option.Property(b => b.PostalCode)
                    .IsRequired().HasMaxLength(20);
            });
        }
    }
}

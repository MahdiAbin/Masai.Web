using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.CartAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Carts
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts", "cart");
            builder.HasKey(c => c.Id);
            builder.HasIndex(x => x.UserId);

            builder.OwnsMany(x => x.Items, option =>
            {
                option.ToTable("Items", "cart");
                option.HasKey(x => x.Id);
                option.HasIndex(x => x.CartId);
                option.HasIndex(x => x.ProductId);
            });
        }
    }
}

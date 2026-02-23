using Infrastructure.Shared;
using Shop.Domain.CartAgg;
using Shop.Domain.CartAgg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Carts
{
    public class CartRepository:BaseRepository<Cart>,ICartRepository
    {
        public CartRepository(AppDBContext context):base(context)
        {
            
        }
    }
}

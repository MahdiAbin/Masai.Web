using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CartAgg
{
    public class CartItem:BaseEntity
    {
        public CartItem(int cartId, int productId, int price, int count)
        {
            CartId = cartId;
            ProductId = productId;
            Price = price;
            Count = count;
        }

        public int CartId { get; private set; }
        public int ProductId { get; private set; }
        public int Price { get; private set; }
        public int Count { get; private set; }
        public int TotalPrice => Count * Price;

        public void IncreaseCount(int count)
        {
            if(Count < 0) 
                throw new NullOrEmptyDomainDataException();
            Count= count;
        }
        public void DecreaseCount(int count)
        {
            if (Count - count <= 0)
                return;
            Count-= count;
        }
    }
}

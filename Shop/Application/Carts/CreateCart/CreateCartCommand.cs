using Common.Application;
using Shop.Domain.CartAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Carts.CreateCart
{
    public class CreateCartCommand:IBaseCommand
    {
        public CreateCartCommand(int userId, int discount, DateTime? lastUpdate, List<CartItem> items)
        {
            UserId = userId;
            Discount = discount;
            LastUpdate = lastUpdate;
            Items = items;
        }

        public int UserId { get; private set; }

        public int Discount { get; private set; }
        public DateTime? LastUpdate { get; private set; }

        public List<CartItem> Items { get; private set; }
    }
}

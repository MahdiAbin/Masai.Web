using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Carts.AddItem
{
    public class AddCartItemCommand:IBaseCommand
    {
        public int CartId { get; private set; }
        public int ProductId { get; private set; }
        public int Price { get; private set; }
        public int Count { get; private set; }
    }
}

using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Orders.AddItem
{
    public class AddItemOrderCommand : IBaseCommand
    {
        public int OrderId { get; private set; }
        public int ProductId { get; private set; }
        public int Count { get; internal set; }
        public int Price { get; private set; }
    }
}

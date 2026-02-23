using Infrastructure.Shared;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Orders
{
    public class OrderRepository:BaseRepository<Order>,IOrderRepository
    {
        public OrderRepository(AppDBContext context) :base(context) 
        {
            
        }
    }
}

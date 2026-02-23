using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Orders.IncreaseCount
{
    public record IncreaseOrderItemCountOrder(int OrderId, int ItemId) : IBaseCommand;
}

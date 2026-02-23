using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Carts.IncreaseCount
{
    public record IncreaseCartItemCommand(int CartId,int ItemId,int Count):IBaseCommand;
}

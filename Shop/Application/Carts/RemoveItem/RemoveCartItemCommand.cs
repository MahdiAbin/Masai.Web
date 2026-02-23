using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Carts.RemoveItem
{
    public record RemoveCartItemCommand(int CartId,int ItemId):IBaseCommand;
}

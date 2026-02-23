using Common.Application;

namespace Application.Orders.DecreaseCount
{
    public record DecreaseOrderItemCountOrder(int OrderId, int ItemId) : IBaseCommand;
}

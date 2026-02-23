using Common.Application;

namespace Shop.Application.Carts.DecreaseCount
{
    public record DecreaseCartItemCommand(int CartId, int ItemId, int Count) : IBaseCommand;
}

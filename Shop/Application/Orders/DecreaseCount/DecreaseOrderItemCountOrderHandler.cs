using Common.Application;
using Shop.Domain.OrderAgg.Repository;

namespace Application.Orders.DecreaseCount
{
    public class DecreaseOrderItemCountOrderHandler : IBaseCommandHandler<DecreaseOrderItemCountOrder>
    {
        private readonly IOrderRepository _repository;

        public DecreaseOrderItemCountOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DecreaseOrderItemCountOrder request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetTracking(request.OrderId);
            if (order == null)
                return OperationResult.NotFound();
            order.DecreaseItemCount(request.ItemId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

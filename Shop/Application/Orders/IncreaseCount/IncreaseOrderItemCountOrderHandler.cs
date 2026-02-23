using Common.Application;
using Shop.Domain.OrderAgg.Repository;

namespace Application.Orders.IncreaseCount
{
    public class IncreaseOrderItemCountOrderHandler : IBaseCommandHandler<IncreaseOrderItemCountOrder>
    {
        private readonly IOrderRepository _repository;

        public IncreaseOrderItemCountOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(IncreaseOrderItemCountOrder request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetTracking(request.OrderId);
            if (order == null)
                return OperationResult.NotFound();
            order.IncreaseItemCount(request.ItemId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

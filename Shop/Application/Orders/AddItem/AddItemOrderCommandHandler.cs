using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.Repository;

namespace Application.Orders.AddItem
{
    internal class AddItemOrderCommandHandler : IBaseCommandHandler<AddItemOrderCommand>
    {
        private readonly IOrderRepository _repository;

        public AddItemOrderCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(AddItemOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetTracking(request.OrderId);
            if (order == null)
                return OperationResult.NotFound();
            var item = new OrderItem(request.OrderId, request.ProductId, request.Count, request.Price);
            order.AddItem(item);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

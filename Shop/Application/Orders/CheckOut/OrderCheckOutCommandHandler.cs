using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.Repository;

namespace Application.Orders.CheckOut
{
    internal class OrderCheckOutCommandHandler : IBaseCommandHandler<OrderCheckOutCommand>
    {
        private readonly IOrderRepository _repository;

        public OrderCheckOutCommandHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(OrderCheckOutCommand request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetTracking(request.OrderId);
            if (order == null)
                return OperationResult.NotFound();
            var address = new OrderAddress(request.Shire, request.City, request.PostalCode, request.PostalAddress
                , request.PhoneNumber, request.Name, request.Family, request.NationalCode);
            order.Checkout(address);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

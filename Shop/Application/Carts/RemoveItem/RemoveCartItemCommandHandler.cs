using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.CartAgg.Repository;

namespace Shop.Application.Carts.RemoveItem
{
    internal class RemoveCartItemCommandHandler : IBaseCommandHandler<RemoveCartItemCommand>
    {
        private readonly ICartRepository _repository;

        public RemoveCartItemCommandHandler(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _repository.GetTracking(request.CartId);
            if (cart == null)
                return OperationResult.NotFound();
            cart.RemoveItem(request.ItemId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

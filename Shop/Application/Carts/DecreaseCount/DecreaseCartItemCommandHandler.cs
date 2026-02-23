using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.CartAgg.Repository;

namespace Shop.Application.Carts.DecreaseCount
{
    internal class DecreaseCartItemCommandHandler : IBaseCommandHandler<DecreaseCartItemCommand>
    {
        private readonly ICartRepository _repository;

        public DecreaseCartItemCommandHandler(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(DecreaseCartItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _repository.GetTracking(request.CartId);
            if (cart == null)
                return OperationResult.NotFound();
            cart.DecreaseCount(request.Count, request.ItemId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

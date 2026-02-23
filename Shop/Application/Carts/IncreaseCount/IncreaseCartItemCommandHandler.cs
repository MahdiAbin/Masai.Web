using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.CartAgg.Repository;

namespace Shop.Application.Carts.IncreaseCount
{
    internal class IncreaseCartItemCommandHandler : IBaseCommandHandler<IncreaseCartItemCommand>
    {
        private readonly ICartRepository _repository;

        public IncreaseCartItemCommandHandler(ICartRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(IncreaseCartItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _repository.GetTracking(request.CartId);
            if (cart == null)
                return OperationResult.NotFound();
            cart.IncreaseCount(request.Count, request.ItemId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

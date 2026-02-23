using Common.Application;
using Shop.Domain.CartAgg;
using Shop.Domain.CartAgg.Repository;

namespace Shop.Application.Carts.CreateCart
{
    internal class CreateCartCommandHandler : IBaseCommandHandler<CreateCartCommand>
    {
        private readonly ICartRepository _repository;

        public CreateCartCommandHandler(ICartRepository? repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(CreateCartCommand request, CancellationToken cancellationToken)
        {
            var cart = new Cart(request.UserId, request.Discount);
            await _repository.AddAsync(cart);
            return OperationResult.Success();
        }
    }
}

using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.CartAgg;
using Shop.Domain.CartAgg.Repository;

namespace Shop.Application.Carts.AddItem
{
    internal class AddCartItemCommandHandler : IBaseCommandHandler<AddCartItemCommand>
    {
        private readonly ICartRepository _repository;

        public AddCartItemCommandHandler(ICartRepository cartRepository)
        {
            _repository = cartRepository;
        }

        public async Task<OperationResult> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
        {
           var cart=await _repository.GetTracking(request.CartId);
            if (cart == null)
               return OperationResult.NotFound();
            var item=new CartItem(request.CartId,request.ProductId,request.Price,request.Count);
            cart.AddItem(item);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

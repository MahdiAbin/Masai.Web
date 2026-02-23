using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.RemoveImage
{
    internal class RemoveProductImageHandler : IBaseCommandHandler<RemoveProductImage>
    {
        private readonly IProductRepository _repository;

        public RemoveProductImageHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(RemoveProductImage request, CancellationToken cancellationToken)
        {
            var product =await _repository.GetTracking(request.ProductId);
            if (product == null)
                return OperationResult.NotFound();
            product.RemoveImage(request.ProductId);
            return OperationResult.Success();
        }
    }
}

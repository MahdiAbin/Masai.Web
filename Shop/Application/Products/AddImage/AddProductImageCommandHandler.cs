using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.AddImage
{
    internal class AddProductImageCommandHandler : IBaseCommandHandler<AddProductImageCommand>
    {
        private readonly IProductRepository _repository;

        public AddProductImageCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(AddProductImageCommand request, CancellationToken cancellationToken)
        {
            var product =await _repository.GetTracking(request.ProductId);
            if (product == null)
                return OperationResult.NotFound();
            var image = new ProductImage(request.ProductId, request.ImageName);
          product.AddImage(image);
            return OperationResult.Success();
        }
    }


}

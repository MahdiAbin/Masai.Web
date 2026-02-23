using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.Edit
{
    internal class EditProductCommandHandler : IBaseCommandHandler<EditProductCommand>
    {
        private readonly IProductRepository _repository;

        public EditProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetTracking(request.ProductId);
            if (product == null)
                return OperationResult.NotFound();
            product.Edit(request.Title, request.Description, request.CategoryId, request.Slug, request.Price
                , request.Discount, request.ImageName);
            return OperationResult.Success();
        }
    }


}

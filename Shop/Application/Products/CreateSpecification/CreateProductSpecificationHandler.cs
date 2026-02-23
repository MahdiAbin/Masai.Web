using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.CreateSpecification
{
    internal class CreateProductSpecificationHandler : IBaseCommandHandler<CreateProductSpecification>
    {
        private readonly IProductRepository _repository;

        public CreateProductSpecificationHandler(IProductRepository? repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(CreateProductSpecification request, CancellationToken cancellationToken)
        {
            var product =await _repository.GetTracking(request.ProductId);
            if (product == null)
                return OperationResult.NotFound();
            foreach (var item in request.SpecificationItems)
            {
                product.SetSpecification(item.Key,item.Value);
            }
            return OperationResult.Success();
        }
    }
}

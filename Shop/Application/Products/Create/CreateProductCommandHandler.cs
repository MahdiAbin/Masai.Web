using Common.Application;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;
using Shop.Domain.ProductAgg.Service;

namespace Shop.Application.Products.Create
{
    internal class CreateProductCommandHandler : IBaseCommandHandler<CreateProductCommand>
    {
        private readonly IProductRepository _repository;
        private readonly IProductDomainService _domainSerivce;

        public CreateProductCommandHandler(IProductRepository repository, IProductDomainService domainSerivce)
        {
            _repository = repository;
            _domainSerivce = domainSerivce;
        }

        public async Task<OperationResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Title, request.Description, request.CategoryId, request.Slug
                , request.Price, request.Discount, request.ImageName, _domainSerivce);
            await _repository.AddAsync(product);
            return OperationResult.Success();
        }
    }
}

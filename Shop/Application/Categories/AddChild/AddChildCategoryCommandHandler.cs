using Common.Application;
using Common.Domain.Exceptions;
using MediatR;
using Shop.Domain.CategoryAgg;
using Shop.Domain.CategoryAgg.Service;

namespace Application.Categories.AddChild
{
    public class AddChildCategoryCommandHandler : IBaseCommandHandler<AddChildCategoryCommand>
    {
        private readonly ICategoryRepository _repository;
        private readonly ICategoryDomainService domainService;
        public AddChildCategoryCommandHandler(ICategoryRepository repository, ICategoryDomainService domainService)
        {
            _repository = repository;
            this.domainService = domainService;
        }

        async Task<OperationResult> IRequestHandler<AddChildCategoryCommand, OperationResult>.Handle(AddChildCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = _repository.Get(request.ParentId);
            if (category == null)
                return OperationResult.NotFound();
            category.AddChild(request.Title, request.Slug, domainService);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

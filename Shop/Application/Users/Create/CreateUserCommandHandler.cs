using Common.Application;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Repository;
using Shop.Domain.UserAgg.Service;

namespace Shop.Application.Users.Create
{
    internal class CreateUserCommandHandler : IBaseCommandHandler<CreateUserCommand>
    {
        private readonly IUserRepository _repository;
        private readonly IUserDomainService userDomainService;

        public CreateUserCommandHandler(IUserRepository repository, IUserDomainService userDomainService)
        {
            _repository = repository;
            this.userDomainService = userDomainService;
        }

        public async Task<OperationResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User(request.FullName, request.PhoneNumber, request.Email, request.Password, userDomainService);
            await _repository.AddAsync(user);
            return OperationResult.Success();
        }
    }
}

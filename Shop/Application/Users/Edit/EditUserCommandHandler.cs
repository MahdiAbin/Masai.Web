using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Repository;
using Shop.Domain.UserAgg.Service;

namespace Shop.Application.Users.Edit
{
    internal class EditUserCommandHandler : IBaseCommandHandler<EditUserCommand>
    {
        private readonly IUserRepository _repository;
        private readonly IUserDomainService userDomainService;

        public EditUserCommandHandler(IUserRepository repository, IUserDomainService UserDomainService)
        {
            _repository = repository;
            userDomainService = UserDomainService;
        }

        public async Task<OperationResult> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetTracking(request.UserId);
            if (user == null)
                return OperationResult.NotFound();
            user.Edit(request.FullName, request.PhoneNumber, request.Email, request.Password
                , request.AvatorName, userDomainService);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

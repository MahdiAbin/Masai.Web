using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Repository;

namespace Shop.Application.Users.ChangePassword
{
    internal class ChangeUserPasswordCommandHandler : IBaseCommandHandler<ChangeUserPasswordCommand>
    {
        private readonly IUserRepository _repository;
        public ChangeUserPasswordCommandHandler(IUserRepository repository)
        {
            _repository = repository;
         
        }
        public async Task<OperationResult> Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetTracking(request.UserId);
            if (user == null)
                return OperationResult.NotFound();
            user.ChangePassword(request.Password);

            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

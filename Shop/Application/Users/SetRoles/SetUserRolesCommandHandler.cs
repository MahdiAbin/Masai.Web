using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Repository;

namespace Shop.Application.Users.SetRoles
{
    internal class SetUserRolesCommandHandler : IBaseCommandHandler<SetUserRolesCommand>
    {
        private readonly IUserRepository? _repository;

        public SetUserRolesCommandHandler(IUserRepository? repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(SetUserRolesCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetTracking(request.UserId);
            if (user == null)
                return OperationResult.NotFound();
            user.SetRoles(request.Roles);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

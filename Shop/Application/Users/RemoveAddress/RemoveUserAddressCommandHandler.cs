using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Repository;

namespace Shop.Application.Users.RemoveAddress
{
    internal class RemoveUserAddressCommandHandler : IBaseCommandHandler<RemoveUserAddressCommand>
    {
        private readonly IUserRepository _repository;

        public RemoveUserAddressCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(RemoveUserAddressCommand request, CancellationToken cancellationToken)
        {
           var user= _repository.Get(request.AddressId);
            if (user == null)
                return OperationResult.NotFound();
            user.DeleteAddress(request.AddressId);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

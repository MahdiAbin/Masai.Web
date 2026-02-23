using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Repository;

namespace Shop.Application.Users.AddAddress
{
    internal class AddUserAddressCommandHandler : IBaseCommandHandler<AddUserAddressCommand>
    {
        private readonly IUserRepository _repository;

        public AddUserAddressCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(AddUserAddressCommand request, CancellationToken cancellationToken)
        {
            var user =await _repository.GetTracking(request.UserId);
            if (user == null)
                return OperationResult.NotFound();
            var address = new UserAddress(request.UserId, request.Shire, request.City, request.PostalCode
                , request.PostalAddress, request.PhoneNumber, request.FullName, request.NationalCode);
            user.AddAddress(address);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

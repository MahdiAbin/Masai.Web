using Common.Application;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Repository;
using Shop.Domain.UserAgg.Service;

namespace Shop.Application.Users.EditAddress
{
    internal class EditUserAddressCommandHandler : IBaseCommandHandler<EditUserAddressCommand>
    {
        private readonly IUserRepository _repository;
        private readonly IUserDomainService domainService;

        public EditUserAddressCommandHandler(IUserRepository repository, IUserDomainService domainService)
        {
            _repository = repository;
            this.domainService = domainService;
        }

        public async Task<OperationResult> Handle(EditUserAddressCommand request, CancellationToken cancellationToken)
        {
            var user =await _repository.GetTracking(request.UserId);
            if (user == null)
                return OperationResult.NotFound();
            var address=new UserAddress(request.UserId,request.Shire,request.City,request.PostalCode
                ,request.PostalAddress,request.PhoneNumber,request.FullName,request.NationalCode);
            user.EditAddress(address);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

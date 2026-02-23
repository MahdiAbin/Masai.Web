using Common.Application;
using MediatR;
using Shop.Domain.UserAgg.ValueObject;

namespace Shop.Application.Users.Register
{
    public record RegisterUserCommand(PhoneNumber phoneNumber, string password) :IBaseCommand;

}

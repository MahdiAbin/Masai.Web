using Common.Application;
using FluentValidation;

namespace Shop.Application.Users.Register
{
    public class RegisterUserCommandValidator:AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.password)
                .NotNull().WithMessage(ValidationMessages.required("رمز عبور"))
                .MinimumLength(11).WithMessage(ValidationMessages.minLength("رمز عبور", 11))
                .MaximumLength(11).WithMessage(ValidationMessages.maxLength("رمز عبور", 11));
        }
    }

}

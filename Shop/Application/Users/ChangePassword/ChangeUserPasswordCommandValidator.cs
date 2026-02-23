using Common.Application;
using FluentValidation;

namespace Shop.Application.Users.ChangePassword
{
    public class ChangeUserPasswordCommandValidator : AbstractValidator<ChangeUserPasswordCommand>
    {
        public ChangeUserPasswordCommandValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationMessages.required("رمز عبور"));
        }
    }
}

using Common.Application;
using FluentValidation;

namespace Shop.Application.Users.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotNull().WithMessage(ValidationMessages.required("نام و نام خوانوادگی"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("نام و نام خوانوادگی", 100));

            RuleFor(x => x.Email)
                .NotNull().WithMessage(ValidationMessages.required("ایمیل"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("ایمیل", 100));

            RuleFor(x => x.PhoneNumber.Value)
                .NotNull().WithMessage(ValidationMessages.required("شماره تلفن"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("شماره تلفن", 100));
          
        }
    }
}

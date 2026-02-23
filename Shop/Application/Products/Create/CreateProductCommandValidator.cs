using Common.Application;
using FluentValidation;

namespace Shop.Application.Products.Create
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotNull().WithMessage(ValidationMessages.required("عنوان"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("",100));

            RuleFor(x => x.Description)
                .NotNull().WithMessage(ValidationMessages.required("عنوان"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("",1000));

            RuleFor(x => x.Price)
              .LessThanOrEqualTo(1000).WithMessage(ValidationMessages.minLength("", 1000));
        }
    }
}

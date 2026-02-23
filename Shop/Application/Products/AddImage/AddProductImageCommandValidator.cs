using Common.Application;
using FluentValidation;

namespace Shop.Application.Products.AddImage
{
    public class AddProductImageCommandValidator : AbstractValidator<AddProductImageCommand>
    {
        public AddProductImageCommandValidator()
        {
            RuleFor(x => x.ImageName)
                .NotNull().WithMessage(ValidationMessages.required("نام عکس"))
                .MaximumLength(50).WithMessage(ValidationMessages.maxLength("نام عکس",50));
        }
    }


}

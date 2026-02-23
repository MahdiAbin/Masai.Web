using Common.Application;
using FluentValidation;

namespace Shop.Application.Products.CreateSpecification
{
    public class CreateProductSpecificationItemValidator : AbstractValidator<ProductSpecificationItem>
    {
        public CreateProductSpecificationItemValidator()
        {
            RuleFor(x => x.Key)
                .NotNull().WithMessage(ValidationMessages.required("نام ویژگی"))
                .MaximumLength(50).WithMessage(ValidationMessages.maxLength("نام ویژگی", 150));
            
            RuleFor(x => x.Value)
                .NotNull().WithMessage(ValidationMessages.required("مقدار ویژگی"))
                .MaximumLength(150).WithMessage(ValidationMessages.maxLength("مقدار ویژگی", 150));
        }
    }
}

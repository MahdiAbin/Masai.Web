using Common.Application;
using FluentValidation;

namespace Shop.Application.Products.Edit
{
    public class EditProductCommandValidator : AbstractValidator<EditProductCommand>
    {
        public EditProductCommandValidator()
        {
            RuleFor(x=>x.Title)
                .NotNull().WithMessage(ValidationMessages.required("عنوان"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("عنوان", 100));

            RuleFor(x=>x.Description)
                .NotNull().WithMessage(ValidationMessages.required("توضیحات"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("توضیحات", 500));

            RuleFor(x=>x.Slug)
                .NotNull().WithMessage(ValidationMessages.required("Slug"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("Slug", 100));

            RuleFor(x=>x.ImageName)
                .NotNull().WithMessage(ValidationMessages.required("عکس"))
                .MaximumLength(100).WithMessage(ValidationMessages.maxLength("عکس", 100));

            RuleFor(x => x.ProductId)
                .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.minLength("کد محصول",0));

            RuleFor(x => x.CategoryId)
                .GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.minLength("کد دسته بندی", 0));

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(1000).WithMessage(ValidationMessages.minLength("قیمت", 0));

            RuleFor(x => x.Discount)
                .GreaterThanOrEqualTo(1000).WithMessage(ValidationMessages.minLength("تخفیف", 0));
        }
    }

}

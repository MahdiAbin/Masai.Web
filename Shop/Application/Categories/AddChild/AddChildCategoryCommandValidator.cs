using Common.Application;
using FluentValidation;

namespace Application.Categories.AddChild
{
    public class AddChildCategoryCommandValidatsor : AbstractValidator<AddChildCategoryCommand>
    {
        public AddChildCategoryCommandValidatsor()
        {
            RuleFor(x => x.Title)
              .NotNull().WithMessage(ValidationMessages.required("عنوان"))
              .MaximumLength(50).WithMessage(ValidationMessages.maxLength("عنوان", 50));

            RuleFor(x => x.Slug)
                .NotNull().WithMessage(ValidationMessages.required("Slug"))
                .MaximumLength(80).WithMessage(ValidationMessages.maxLength("Slug", 80));
        }
    }
}

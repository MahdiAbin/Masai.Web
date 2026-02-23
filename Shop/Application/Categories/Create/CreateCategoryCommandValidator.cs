using Common.Application;
using FluentValidation;

namespace Application.Categories.Create
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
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

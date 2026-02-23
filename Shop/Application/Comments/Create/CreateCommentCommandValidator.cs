using Common.Application;
using FluentValidation;

namespace Application.Comments.Create
{
    public class CreateCommentCommandValidator:AbstractValidator<CreateCommentCommand>
    {
        public CreateCommentCommandValidator()
        {
            RuleFor(x => x.Text)
                .NotNull().WithMessage(ValidationMessages.required("متن"));
        }
    }
}

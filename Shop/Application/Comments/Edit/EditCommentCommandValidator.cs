using Common.Application;
using FluentValidation;

namespace Application.Comments.Edit
{
    public class EditCommentCommandValidator : AbstractValidator<EditCommentCommand>
    {
        public EditCommentCommandValidator()
        {
            RuleFor(x => x.Text)
                .NotNull().WithMessage(ValidationMessages.required("متن"));
        }
    }
}

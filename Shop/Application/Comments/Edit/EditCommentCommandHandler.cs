using Common.Application;
using Shop.omain.CommentAgg.Repository;

namespace Application.Comments.Edit
{
    internal class EditCommentCommandHandler : IBaseCommandHandler<EditCommentCommand>
    {
        private readonly ICommentRepository _repository;

        public EditCommentCommandHandler(ICommentRepository repository)
        {
            _repository = repository;
        }

        public async Task<OperationResult> Handle(EditCommentCommand request, CancellationToken cancellationToken)
        {
            var comment=await _repository.GetAsync(request.Id);
            if (comment == null)
                return OperationResult.NotFound();
            comment.Edit(request.Text);
            await _repository.Save();
            return OperationResult.Success();
        }
    }
}

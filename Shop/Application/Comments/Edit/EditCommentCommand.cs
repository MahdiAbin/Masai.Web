using Common.Application;


namespace Application.Comments.Edit
{
    public record EditCommentCommand(int Id,string Text):IBaseCommand;
}

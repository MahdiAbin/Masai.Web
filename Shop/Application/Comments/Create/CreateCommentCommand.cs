using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Comments.Create
{
    public record CreateCommentCommand(int UserId, int ProductId, string Text):IBaseCommand;
}

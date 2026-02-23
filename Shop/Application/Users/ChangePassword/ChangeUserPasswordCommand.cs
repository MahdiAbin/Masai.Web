using Common.Application;
using Shop.Domain.UserAgg.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Users.ChangePassword
{
    public record ChangeUserPasswordCommand(int UserId,string Password):IBaseCommand;
}

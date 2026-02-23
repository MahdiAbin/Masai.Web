using Common.Application;
using Shop.Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Users.SetRoles
{
    public class SetUserRolesCommand:IBaseCommand
    {
        public SetUserRolesCommand(int userId, List<UserRole> roles)
        {
            UserId = userId;
            Roles = roles;
        }

        public int UserId { get; set; }
        public List<UserRole> Roles{ get; set; }
    }
}

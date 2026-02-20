using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.UserAgg
{
    public class UserRole:BaseEntity
    {
        public UserRole(int userId, int roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }
        public int UserId { get; internal set; }
        public int RoleId { get; private set; }
    }
}

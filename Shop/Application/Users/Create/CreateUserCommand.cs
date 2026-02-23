using Common.Application;
using Shop.Domain.UserAgg.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Users.Create
{
    public class CreateUserCommand : IBaseCommand
    {
        public CreateUserCommand(string fullName, PhoneNumber phoneNumber, string email, string password
            , string avatorName, bool isActive)
        {
            FullName = fullName;
            PhoneNumber = phoneNumber;
            Email = email;
            Password = password;
            AvatorName = avatorName;
            IsActive = isActive;
        }

        public string FullName { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string AvatorName { get; set; }
        public bool IsActive { get; set; }
    }
}

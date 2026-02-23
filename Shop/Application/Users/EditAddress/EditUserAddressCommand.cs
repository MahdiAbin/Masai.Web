using Common.Application;
using Shop.Domain.UserAgg.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Users.EditAddress
{
    public class EditUserAddressCommand:IBaseCommand
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Shire { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string PostalAddress { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public string FullName { get; set; }
        public string NationalCode { get; set; }
    }
}

using Common.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Orders.CheckOut
{
    public class OrderCheckOutCommand : IBaseCommand
    {
        public OrderCheckOutCommand(int orderId, string shire, string city, string postalCode
            , string postalAddress, string phoneNumber, string name, string family, string nationalCode)
        {
            OrderId = orderId;
            Shire = shire;
            City = city;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
        }

        public int OrderId { get; set; }
        public string Shire { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string PostalAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }
        public string NationalCode { get; set; }
    }

    public class OrderCheckOutCommandValidator : AbstractValidator<OrderCheckOutCommand>
    {
        public OrderCheckOutCommandValidator()
        {
            
        }
    }
}

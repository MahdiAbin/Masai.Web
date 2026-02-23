using Common.Domain;
using Shop.Domain.UserAgg.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.UserAgg
{
    public class UserAddress : BaseEntity
    {
        public UserAddress(int userId, string shire, string city, string postalCode
            , string postalAddress, PhoneNumber phoneNumber, string fullName
            , string nationalCode)
        {
            UserId = userId;
            Shire = shire;
            City = city;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            PhoneNumber = phoneNumber;
            FullName = fullName;
            NationalCode = nationalCode;
            ActiveAddress = false;
        }

        public long UserId { get; internal set; }
        public string Shire { get; private set; }
        public string City { get; private set; }
        public string PostalCode { get; private set; }
        public string PostalAddress { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }
        public string FullName{get; private set;}
        public string NationalCode { get; private set; }
        public bool ActiveAddress { get; internal set; }


        public void SetActive()
        {
          ActiveAddress = true;
        }
        public void SetDeActive()
        {
          ActiveAddress = false;
        }
    }
}

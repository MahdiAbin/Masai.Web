

using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.UserAgg.ValueObject
{
    public class PhoneNumber : BaseValueObject
    {
        public string Value { get; private set; }

        public PhoneNumber(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length != 11)
                throw new InvalidDomainDataException("شماره تلفن وارد شده نامعتبر است");
            Value = value;
        }
    }
}

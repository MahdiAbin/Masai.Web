using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Domain.Exceptions
{
    public class NullOrEmptyDomainDataException:BaseDomainException
    {
        public NullOrEmptyDomainDataException()
        {
            
        }
        public NullOrEmptyDomainDataException(string message):base(message) 
        {
            
        }

        public static void CheckString(string message,string nameOfField)
        {
            if (string.IsNullOrEmpty(message))
                throw new NullOrEmptyDomainDataException($"{nameOfField} را وارد کنید");
        }
    }
}

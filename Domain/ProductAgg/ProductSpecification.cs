using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.ProductAgg
{
    public class ProductSpecification:BaseEntity
    {
        public ProductSpecification(int productId, string key, string value)
        {
            ProductId = productId;
            NullOrEmptyDomainDataException.CheckString(key, "نام ویژگی");
            NullOrEmptyDomainDataException.CheckString(value, "مقدار ویژگی");
            Key = key;
            Value = value;
        }

        public int ProductId { get; internal set; }
        public string Key { get; private set; }
        public string Value{ get;private set; }
    }
}

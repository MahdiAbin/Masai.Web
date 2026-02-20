using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.ProductAgg
{
    public class ProductImage:BaseEntity
    {
        public ProductImage(int productId, string imageName)
        {
            ProductId = productId;
            NullOrEmptyDomainDataException.CheckString(imageName, "نام عکس");
            ImageName = imageName;
        }

        public int ProductId { get; internal set; }
        public string ImageName { get;private set; }
    }
}

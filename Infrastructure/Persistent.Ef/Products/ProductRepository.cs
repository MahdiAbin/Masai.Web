using Infrastructure.Shared;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Products
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
      
        public ProductRepository(AppDBContext context):base(context)
        {
          
        }
    }
}

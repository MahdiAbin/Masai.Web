using Infrastructure.Shared;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Categories
{
    public class CategoryRepository:BaseRepository<Category> , ICategoryRepository
    {
        public CategoryRepository(AppDBContext context):base(context) 
        {
            
        }
    }
}

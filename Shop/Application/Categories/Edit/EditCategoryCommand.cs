using Common.Application;
using Shop.Domain.CategoryAgg.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Categories.Edit
{
    public record EditCategoryCommand(int Id, string Title, string Slug, ICategoryDomainService service) :IBaseCommand;
}

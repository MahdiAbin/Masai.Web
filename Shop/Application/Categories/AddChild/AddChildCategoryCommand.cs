using Application.Categories.Create;
using Common.Application;
using Shop.Domain.CategoryAgg.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Categories.AddChild
{
    public class AddChildCategoryCommand: IBaseCommand
    {
        public int ParentId { get; set; }
        public string Title { get; set; }
        public  string Slug { get; set; }
    }
}

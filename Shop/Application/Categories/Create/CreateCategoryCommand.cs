using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Categories.Create
{
    public class CreateCategoryCommand:IBaseCommand
    {
        public CreateCategoryCommand(string title, string slug, int? parentId)
        {
            Title = title;
            Slug = slug;
            ParentId = parentId;
        }

        public string Title { get;  set; }
        public string Slug { get;  set; }
        public int? ParentId { get; set; }
    }
}

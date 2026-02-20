using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Shop.Domain.CategoryAgg.Service;


namespace Shop.Domain.CategoryAgg
{
    public class Category : AggregateRoot
    {
        public Category(string title, string slug,ICategoryDomainService service)
        {
            Slug = slug.ToSlug();
            Guard(title, slug, service);
            Title = title;
            Childs = new List<Category>();
        }

        public string Title { get; private set; }
        public string Slug{ get; private set; }
        public int? ParentId { get; private set; }

        public List<Category> Childs{ get; private set; }
        public void Edit(string title, string slug, ICategoryDomainService service)
        {
            slug = slug?.ToSlug();
            Guard(title, slug, service);
            Title = title;
            Slug = slug;
        }

        public void AddChild(string title, string slug, ICategoryDomainService service)
        {
            Childs.Add(new Category(title, slug, service)
            {
                ParentId = ParentId,
            });
        }


        public void Guard(string title,string  slug,ICategoryDomainService service)
        {
            NullOrEmptyDomainDataException.CheckString(title, "نام");
            NullOrEmptyDomainDataException.CheckString(slug, "Slug");
        }
    }
}

using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Shop.Domain.ProductAgg.Service;


namespace Shop.Domain.ProductAgg
{
    public class Product : AggregateRoot
    {
        private Product()
        {
            
        }
        public Product(string title, string description, int categoryId, string slug, int price, int discount
            , string imageName,IProductDomainService service)
        {
            Guard(title, description, imageName, categoryId, slug, price, discount);
            if (service.IsSlugExist(slug))
                throw new InvalidDomainDataException("Slug تکراری است");

            Title = title;
            Description = description;
            CategoryId = categoryId;
            Slug = slug.ToSlug();
            Price = price;
            Discount = discount;
            ImageName = imageName;
        }

        public string Title { get; private set; }
        public string Description { get; private set; }
        public string ImageName { get; private set; }
        public int CategoryId { get; private set; }
        public string Slug { get; private set; }
        public int Price { get; private set; }
        public int Discount { get; private set; }


        public List<ProductImage>images{ get; private set; }
        public List<ProductSpecification>Specifications{ get; private set; }

        public void Edit(string title, string description, int categoryId, string slug, int price, int discount
            ,string imageName)
        { 
            Guard(title, description,imageName, categoryId, slug, price, discount);
            Title = title;
            Description = description;
            CategoryId = categoryId;
            Slug = slug;
            Price = price;
            Discount = discount;
        }
        public void SetProductImage(string imageName)
        {
            NullOrEmptyDomainDataException.CheckString(imageName,nameof(imageName));
            ImageName= imageName;
        }
        public void AddImage(ProductImage image)
        {
            image.ProductId = Id;
            images.Add(image);
        }
        public void RemoveImage(int imageId)
        {
            var image=images.FirstOrDefault(x => x.Id == imageId);
            if (image == null)
                throw new NullOrEmptyDomainDataException("عکس پیدا نشد");
            images.Remove(image);
        }
        public void SetSpecification(List<ProductSpecification> specifications)
        {
            specifications.ForEach(s=>s.ProductId = Id);
            Specifications=specifications;
        }

        private void Guard(string title, string description,string imageName, int categoryId, string slug, int price, int discount)
        {
            NullOrEmptyDomainDataException.CheckString(title, "نام");
            NullOrEmptyDomainDataException.CheckString(description, "توضیحات");
            NullOrEmptyDomainDataException.CheckString(imageName, "عکس");
            NullOrEmptyDomainDataException.CheckString(slug, "Slug");
            if (categoryId == 0)
                throw new InvalidDomainDataException();
            if (price< 1000)
                throw new InvalidDomainDataException();
            if (discount< 1000)
                throw new InvalidDomainDataException();
        }
    }
}

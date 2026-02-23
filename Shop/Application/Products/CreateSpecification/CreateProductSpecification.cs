using Common.Application;
using FluentValidation;

namespace Shop.Application.Products.CreateSpecification
{
    public class CreateProductSpecification : IBaseCommand
    {
        public CreateProductSpecification(int productId, List<ProductSpecificationItem> specificationItems)
        {
            ProductId = productId;
            SpecificationItems = specificationItems;
        }

        public int ProductId { get; set; }
        public List<ProductSpecificationItem> SpecificationItems { get; set; }
    }
}

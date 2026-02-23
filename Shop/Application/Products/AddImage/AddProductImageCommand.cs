using Common.Application;

namespace Shop.Application.Products.AddImage
{
    public record AddProductImageCommand(int ProductId, string ImageName) : IBaseCommand;


}

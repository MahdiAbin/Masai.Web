using Common.Application;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Products.Edit
{
    public record EditProductCommand(int ProductId, string Title, string Description, int CategoryId, string Slug
        , int Price, int Discount, string ImageName) : IBaseCommand;

}

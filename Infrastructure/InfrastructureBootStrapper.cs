using Infrastructure.Persistent.Dapper;
using Infrastructure.Persistent.Ef;
using Infrastructure.Persistent.Ef.Carts;
using Infrastructure.Persistent.Ef.Categories;
using Infrastructure.Persistent.Ef.Comments;
using Infrastructure.Persistent.Ef.Orders;
using Infrastructure.Persistent.Ef.Products;
using Infrastructure.Persistent.Ef.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.CartAgg.Repository;
using Shop.Domain.CategoryAgg;
using Shop.Domain.OrderAgg.Repository;
using Shop.Domain.ProductAgg.Repository;
using Shop.Domain.UserAgg.Repository;
using Shop.omain.CommentAgg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class InfrastructureBootStrapper
    {
        public static void Init(IServiceCollection services,string connectionString)
        {
            services.AddTransient<IUserRepository, UserRepository>()
                .AddTransient<ICartRepository, CartRepository>()
                .AddTransient<ICategoryRepository, CategoryRepository>()
                .AddTransient<IProductRepository, ProductRepository>()
                .AddTransient<ICommentRepository, CommentRepository>()
                .AddTransient<IOrderRepository, OrderRepository>();


            services.AddTransient(_ =>new DapperContext(connectionString));
            services.AddDbContext<AppDBContext>(option =>
            {
                option.UseSqlServer(connectionString);
            });
        }

    }
}

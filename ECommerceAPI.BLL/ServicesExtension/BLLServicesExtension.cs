using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceAPI.BLL
{
    public static class BLLServicesExtension
    {
        public static void AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthManager, AuthManager>();
            services.AddScoped<ICategoryManager, CategoryManager>();
            services.AddScoped<IProductManager, ProductManager>();
            services.AddScoped<ICartManager, CartManager>();
            services.AddScoped<IOrderManager, OrderManager>();
            services.AddScoped<IAppRoleManager, AppRoleManager>();
            services.AddValidatorsFromAssembly(typeof(BLLServicesExtension).Assembly);
        }
    }
}

using Application.IRepositories;
using Application.IRepository;
using Application.IServices;
using Application.IServices.ExternalServices;
using Application.Mappings;
using Application.Services;
using Infrastructure.ExternalServices;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));

			// AutoMapper
			services.AddAutoMapper(typeof(MappingProfile));

			// Repositories
			services.AddScoped<IProductRepository, ProductRepository>();
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ICategoryService, CategoryService>();

            // Services
            services.AddScoped<IProductService, ProductService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            // External Services
            services.AddScoped<IService1, Service1>();

			return services;
		}
	}
}

using ESavarApp.BusinessLogic.Caching;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Helpers;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ESavarApp.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationDbContexts(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
               options.UseSqlServer(config.GetConnectionString("AppDB")));

            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(config.GetConnectionString("IdentityConnection")));

            return services;
        }

        public static IServiceCollection AddApplicationIdentity(IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDBContext>()
                                                             .AddDefaultTokenProviders();

            return services;
        }

        public static IServiceCollection AddApplicationRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<,,,>), typeof(GenericRepository<,,,>));
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ISellerRepository, SellerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ICheckOutRepository, CheckOutRepository>();
            services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
            services.AddTransient<IAccountRepository, AccountRepository>();
            //services.AddScoped<IOrderService>();

            return services;
        }

        public static IServiceCollection AddAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
             {
                cfg.AddProfile<CustomerAutoMapper>();
                cfg.AddProfile<SellerAutoMapperProfile>();
                cfg.AddProfile<ProductAutoMapper>();
                cfg.AddProfile<ShoppingCartAutoMapper>();
                cfg.AddProfile<OrderAutoMapper>();
                cfg.AddProfile<CheckOutAutoMapper>();
             });

            return services;
        }

        public static IServiceCollection AddApplicationCaching(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddLazyCache();
            services.AddScoped<ICacheProvider, CacheProvider>();

            return services;
        }

        public static IServiceCollection AddApplicationCors(this IServiceCollection services)
        {
            services.AddCors(policy => policy.AddPolicy("corsPolicy", build =>
            {
                build.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
            }));

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
        {
            services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.SaveToken = true;
                option.RequireHttpsMetadata = false;
                option.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = config["JWT:ValidAudience"],
                    ValidIssuer = config["JWT:ValidIssuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Secret"]))
                };
            });

            return services;
        }
    }
}

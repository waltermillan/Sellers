using Infrastructure.Services;
using Core.Interfases;
using Core.Services;
using Infrastructure.Logging;

namespace API.Extensions;
public static class ApplicationServiceExtensions
{
    public static void ConfigureCors(this IServiceCollection services) =>
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder =>
                builder.WithOrigins("http://localhost:4200", "http://localhost:9876")  // Allows only this origins in development
                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                    .AllowAnyHeader()
                    .WithExposedHeaders("X-Total-Count"));

        });

    public static void ConfigureServices(this IServiceCollection services)
    {
        // Register the repository
        services.AddScoped<ISellerRepository, SellerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IBuyerRepository, BuyerRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISaleProcessedRepository, SaleProcessedRepository>();
        services.AddScoped<ISaleHistoricRepository, SaleHistoricRepository>();
        services.AddScoped<ISalesProcessingService, SalesProcessingService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<ISellerService, SellerService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBuyerService, BuyerService>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<ISaleDTOService, SaleDTOService>();

        services.AddScoped<ILoggingService, SerilogLoggingService>();

    }
}

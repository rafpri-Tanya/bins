using BinStoreScanner.Core;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BinStoreScanner.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cfg.GetConnectionString("DefaultConnection")));
        services.AddIdentityCore<ApplicationUser>().AddRoles<Microsoft.AspNetCore.Identity.IdentityRole>().AddEntityFrameworkStores<AppDbContext>();
        services.AddHangfire(c => c.UseSimpleAssemblyNameTypeSerializer().UseRecommendedSerializerSettings().UseSqlServerStorage(cfg.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions { PrepareSchemaIfNecessary = true }));
        services.AddHangfireServer();
        services.AddMemoryCache();
        services.AddScoped<IBarcodeService, ZxingBarcodeService>();
        services.AddScoped<IOcrService, StubOcrService>();
        services.AddScoped<IEmbeddingService, StubEmbeddingService>();
        services.AddScoped<IScanPipeline, ScanPipeline>();
        services.AddScoped<ScanJobs>();
        services.AddScoped<ISellerConnector, MockSellerConnector>();
        services.AddScoped<ISellerConnector, EbayConnector>();
        services.AddScoped<ISellerConnector, WalmartConnector>();
        services.AddScoped<ISellerConnector, AmazonPaApiConnector>();
        return services;
    }
}

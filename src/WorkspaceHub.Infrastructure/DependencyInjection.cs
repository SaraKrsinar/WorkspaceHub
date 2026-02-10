using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkspaceHub.Application.Interfaces;
using WorkspaceHub.Infrastructure.BackgroundJobs;
using WorkspaceHub.Infrastructure.Caching;
using WorkspaceHub.Infrastructure.Messaging;
using WorkspaceHub.Infrastructure.Persistence;

namespace WorkspaceHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis") ?? "localhost:6379";
            options.InstanceName = "WorkspaceHub:";
        });

        services.AddScoped<ICacheService, RedisCacheService>();

        services.AddSingleton<InMemoryMessageBus>();
        services.AddSingleton<IMessageBus>(provider =>
            provider.GetRequiredService<InMemoryMessageBus>());

        services.AddHostedService<TenantEventProcessorService>();

        return services;
    }
}

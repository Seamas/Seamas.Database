using Castle.DynamicProxy;
using Microsoft.Extensions.DependencyInjection;
using Wang.Seamas.Database.Aop.Interceptors;

namespace Wang.Seamas.Database.Aop.Extensions;

public static class ConfigureServices
{
    public static void AddTransactionalProxy<TService, TImplementation>(this IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
    {
        services.AddScoped<TImplementation>();
        services.AddScoped<TService>(sp =>
        {
            var implementation = sp.GetRequiredService<TImplementation>();
            var interceptor = sp.GetRequiredService<TransactionAsyncInterceptor>();

            var proxyGenerator = new ProxyGenerator();
            return proxyGenerator.CreateInterfaceProxyWithTarget<TService>(implementation, interceptor);
        });
    }

    public static void AddTransactionInterceptor(this IServiceCollection services)
    {
        services.AddScoped<TransactionAsyncInterceptor>();
    }
}
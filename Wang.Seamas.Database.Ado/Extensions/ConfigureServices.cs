using Microsoft.Extensions.DependencyInjection;
using Wang.Seamas.Database.Aop;

namespace Wang.Seamas.Database.Ado.Extensions;

public static class ConfigureServices
{
    public static void ConfigAdoTransactionManager(this IServiceCollection service)
    {
        service.AddScoped<ITransactionManager, AdoTransactionManager>();
    }
}
using System.Data;
using Microsoft.Extensions.DependencyInjection;
using Wang.Seamas.Database.Aop;

namespace Wang.Seamas.Database.Ado.Extensions;

public static class ConfigureServices
{
    public static void ConfigAdoDbContext(this IServiceCollection service, Func<IDbConnection> connectionFactory)
    {
        service.AddScoped<Func<IDbConnection>>(sp => connectionFactory);
        service.AddScoped<IDbContext, DbContext>();
        service.AddScoped<ITransactionManager, DbContext>();
    }
}
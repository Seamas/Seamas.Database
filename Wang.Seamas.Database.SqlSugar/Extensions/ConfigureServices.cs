using Microsoft.Extensions.DependencyInjection;
using Wang.Seamas.Database.Aop;

namespace Wang.Seamas.Database.SqlSugar.Extensions;

public static class ConfigureServices
{
    public static void ConfigSqlSugarTransaction(this IServiceCollection service)
    {
        service.AddScoped<ITransactionManager, SqlSugarContext>();
    }
}
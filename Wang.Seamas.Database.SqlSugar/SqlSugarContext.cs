using SqlSugar;
using Wang.Seamas.Database.Aop;
using Wang.Seamas.Database.Aop.BaseManager;

namespace Wang.Seamas.Database.SqlSugar;

public class SqlSugarContext(ISqlSugarClient sqlSugarClient) : AbstractTransactionManager, IDisposable
{
    
    public void Dispose()
    {
        Current?.Dispose();
        sqlSugarClient.Dispose();
    }

    protected override ITransaction CreateTransaction()
    {
        return new SqlSugarTransaction(sqlSugarClient);
    }
}
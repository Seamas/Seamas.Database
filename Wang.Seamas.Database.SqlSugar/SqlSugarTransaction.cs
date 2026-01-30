using SqlSugar;
using Wang.Seamas.Database.Aop;

namespace Wang.Seamas.Database.SqlSugar;

public class SqlSugarTransaction(ISqlSugarClient sqlSugarClient) : ITransaction
{
    
    public void Dispose()
    {
    }

    public void Commit()
    {
        sqlSugarClient.Ado.CommitTran();
    }

    public void Rollback()
    {
        sqlSugarClient.Ado.RollbackTran();
    }
}
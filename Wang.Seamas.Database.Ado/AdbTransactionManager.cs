using System.Data;
using Wang.Seamas.Database.Aop;
using Wang.Seamas.Database.Aop.BaseManager;

namespace Wang.Seamas.Database.Ado;

public class AdoTransactionManager(IDbConnection dbConnection) : AbstractTransactionManager
{
    protected override ITransaction CreateTransaction()
    {
        var beginTransaction = dbConnection.BeginTransaction();
        return new AdoTransaction(beginTransaction);
    }
}
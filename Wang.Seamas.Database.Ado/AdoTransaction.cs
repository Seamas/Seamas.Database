using System.Data;
using Wang.Seamas.Database.Aop;

namespace Wang.Seamas.Database.Ado;

public class AdoTransaction(IDbTransaction dbTransaction) : ITransaction
{
    
    private bool _disposed;
    private bool _completed;
    
    public void Dispose()
    {
        if (_disposed) return;
        
        if (!_completed)
        {
            dbTransaction.Rollback();
        }
        dbTransaction.Dispose();
        _disposed = true;
    }

    public void Commit()
    {
        if (!_disposed && !_completed)
        {
            dbTransaction.Commit();
            _completed = true;
        }
    }

    public void Rollback()
    {
        if (!_disposed && !_completed)
        {
            dbTransaction.Rollback();
            _completed = true;
        }
    }
}
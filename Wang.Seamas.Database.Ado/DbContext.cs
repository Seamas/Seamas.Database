using System.Data;
using Wang.Seamas.Database.Aop;
using Wang.Seamas.Database.Aop.BaseManager;

namespace Wang.Seamas.Database.Ado;

public class DbContext : AbstractTransactionManager,  IDbContext, IDisposable
{
    private readonly Func<IDbConnection> _connectionFactory;
    
    private IDbConnection? _connection;
    public IDbConnection Connection => _connection ??= CreateConnection();

    public DbContext(Func<IDbConnection> connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    
    private IDbConnection CreateConnection()
    {
        var conn = _connectionFactory();
        // 在上下文创建时打开连接
        conn.Open(); 
        return conn;
    }
    
    
    protected override ITransaction CreateTransaction()
    {
        return new AdoTransaction(Connection.BeginTransaction(IsolationLevel.ReadCommitted));
    }


    public void Dispose()
    {
        Current?.Dispose();
        _connection?.Dispose();
    }
}
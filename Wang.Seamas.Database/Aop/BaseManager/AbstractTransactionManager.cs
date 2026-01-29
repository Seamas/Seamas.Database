namespace Wang.Seamas.Database.Aop.BaseManager;

/// <summary>
/// 只考虑事务传播
/// 不考虑在事务中另启事务
/// </summary>
public abstract class AbstractTransactionManager : ITransactionManager
{

    private ITransaction? _current; 
    
    public ITransaction BeginTransaction()
    {
        if (HasActiveTransaction())
        {
            return _current!;
        }
        _current = CreateTransaction();
        return _current;
    }
    
    protected abstract ITransaction CreateTransaction();

    public bool HasActiveTransaction() => _current != null;

    public ITransaction? GetCurrentTransaction() => _current;

    public ITransaction? RemoveCurrentTransaction() => _current = null;
}
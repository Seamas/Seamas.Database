namespace Wang.Seamas.Database.Aop.BaseManager;

/// <summary>
/// 只考虑事务传播
/// 不考虑在事务中另启事务
/// </summary>
public abstract class AbstractTransactionManager : ITransactionManager
{

    protected ITransaction? Current; 
    
    public ITransaction BeginTransaction()
    {
        if (HasActiveTransaction())
        {
            return Current!;
        }
        Current = CreateTransaction();
        return Current;
    }
    
    protected abstract ITransaction CreateTransaction();

    public bool HasActiveTransaction() => Current != null;

    public ITransaction? GetTransaction() => Current;

    public void RemoveCurrentTransaction() => Current = null;
}
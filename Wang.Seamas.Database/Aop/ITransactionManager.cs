namespace Wang.Seamas.Database.Aop;

public interface ITransactionManager
{
    ITransaction BeginTransaction();

    bool HasActiveTransaction();

    ITransaction? GetTransaction();

    void RemoveCurrentTransaction();
}
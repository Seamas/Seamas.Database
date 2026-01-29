namespace Wang.Seamas.Database.Aop;

public interface ITransaction : IDisposable
{
    void Commit();

    void Rollback();
}
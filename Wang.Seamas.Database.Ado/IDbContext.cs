using System.Data;

namespace Wang.Seamas.Database.Ado;

public interface IDbContext
{
    IDbConnection Connection { get; }
}
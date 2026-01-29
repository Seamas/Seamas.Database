using Dapper;
using Wang.Seamas.Database.Ado;

namespace AopTest;

public class AService(IDbContext dbContext) : IAService
{
    
    public void Add(A a)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";
        var id = dbContext.Connection.QuerySingle<int>(sql, new { a.Name });
        a.Id = id;
    }

    public int AddRange(IEnumerable<A> enumerable)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";

        return dbContext.Connection.Execute(sql, enumerable);
    }

    public async Task AddAsync(A a)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";
        var id = await dbContext.Connection.QuerySingleAsync<int>(sql, new { a.Name });
        a.Id = id;
    }

    public Task<int> AddRangeAsync(IEnumerable<A> enumerable)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";

        return dbContext.Connection.ExecuteAsync(sql, enumerable);
    }

    public void DeleteAll()
    {
        var sql = "delete from a where true";
        dbContext.Connection.Execute(sql);
    }
}
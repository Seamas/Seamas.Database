using System.Data;
using Dapper;

namespace AopTest;

public class AService(IDbConnection dbConnection) : IAService
{
    
    public void Add(A a)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";
        var id = dbConnection.QuerySingle<int>(sql, new { a.Name });
        a.Id = id;
    }

    public int AddRange(IEnumerable<A> enumerable)
    {
        var result = 0;
        var sql = "insert into a (name) values (@Name) RETURNING id;";

        return dbConnection.Execute(sql, enumerable);
    }

    public async Task AddAsync(A a)
    {
        var sql = "insert into a (name) values (@Name) RETURNING id;";
        var id = await dbConnection.QuerySingleAsync<int>(sql, new { a.Name });
        a.Id = id;
    }

    public Task<int> AddRangeAsync(IEnumerable<A> enumerable)
    {
        var result = 0;
        var sql = "insert into a (name) values (@Name) RETURNING id;";

        return dbConnection.ExecuteAsync(sql, enumerable);
    }

    public void DeleteAll()
    {
        var sql = "delete from a where true";
        dbConnection.Execute(sql);
    }
}
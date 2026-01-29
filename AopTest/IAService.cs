using Wang.Seamas.Database.Attributes;

namespace AopTest;

public interface IAService
{
    void Add(A a);
    
    [Transactional]
    int AddRange(IEnumerable<A> enumerable);

    
    Task AddAsync(A a);

    [Transactional]
    Task<int> AddRangeAsync(IEnumerable<A> enumerable);


    void DeleteAll();
}
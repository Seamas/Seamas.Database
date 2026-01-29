using Castle.DynamicProxy;
using Npgsql;
using Wang.Seamas.Database.Ado;
using Wang.Seamas.Database.Aop.Interceptors;

namespace AopTest;

public class Tests
{
    private IAService service;
    
    [SetUp]
    public void Setup()
    {
        var connectionString = File.ReadAllText("./connectionString.txt");
        
        var dbContext = new DbContext(() => new NpgsqlConnection(connectionString));
        var generator = new ProxyGenerator();
        var asyncInterceptor = new TransactionAsyncInterceptor(dbContext);
        var aService = new AService(dbContext);

        service = generator.CreateInterfaceProxyWithTarget<IAService>(aService, asyncInterceptor);
    }

    [Test]
    public async Task Test1()
    {
        
        var a1 = new A
        {
            Name = "1"
        };

        var a2 = new A
        {
            Name = "2"
        };

        var a3 = new A
        {
            Name = "3"
        };
        var a4 = new A
        {
            Name = "4"
        };
        var a5 = new A()
        {
            Name = "5"
        };

        try
        {
            service.Add(a1);
            await service.AddAsync(a4);
            await service.AddRangeAsync([a5, a3]);

            service.AddRange([a2, a3]);
        }
        finally
        {
            service.DeleteAll();
        }
        Assert.Pass();
    }
}
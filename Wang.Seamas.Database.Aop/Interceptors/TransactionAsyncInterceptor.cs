using System.Reflection;
using Castle.DynamicProxy;
using Wang.Seamas.Database.Attributes;

namespace Wang.Seamas.Database.Aop.Interceptors;

/// <summary>
/// 异步方法拦截
/// 会根据返回值，自动使用 InterceptAsync 或 InterceptAsync&lt;TResult&gt;
/// 如果是同步方法，会转换成异步方法
/// 这就是为什么异步方法中对 invocation.ReturnValue 进行判断并等待的原因
/// </summary>
/// <param name="transactionManager"></param>
public class TransactionAsyncInterceptor(ITransactionManager transactionManager) : AsyncInterceptorBase
{

    #region 拦截器方法
    
    protected override async Task InterceptAsync(IInvocation invocation, IInvocationProceedInfo proceedInfo, Func<IInvocation, IInvocationProceedInfo, Task> proceed)
    {
        await HandleTransactionAsync<object>(invocation, async (x) =>
        {
            invocation.Proceed();
            if (invocation.ReturnValue is Task task)
            {
                await task;
            }
            return null!;
        });
    }

    protected override async Task<TResult> InterceptAsync<TResult>(IInvocation invocation, IInvocationProceedInfo proceedInfo, Func<IInvocation, IInvocationProceedInfo, Task<TResult>> proceed)
    {
        return await HandleTransactionAsync<TResult>(invocation, async (x) =>
        {
            invocation.Proceed();
            if (invocation.ReturnValue is Task<TResult> task)
            {
                return await task;
            }
            return (TResult) invocation.ReturnValue!;
        });
    }
    

    #endregion

    #region 私有方法

    private (ITransaction transaction, bool isNew) GetTransaction()
    {
        var hasActiveTransaction = transactionManager.HasActiveTransaction();
        if (hasActiveTransaction)
        {
            return (transactionManager.GetCurrentTransaction()!, false);
        }

        return (transactionManager.BeginTransaction(), true);
    } 
    
    
    private async Task<T> HandleTransactionAsync<T>(IInvocation invocation, Func<IInvocation, Task<T>> proceed)
    {
        var method = invocation.Method;
        var attribute = method.GetCustomAttribute<TransactionalAttribute>();

        if (attribute == null)
        {
            return await proceed(invocation);
        }

        // 获取事务
        var (transaction, isNew) = GetTransaction();
            
        try
        {
            var result = await proceed(invocation);

            if (isNew)
            {
                transaction.Commit();
            }

            return result;
        }
        catch
        {
            if (isNew)
            {
                transaction.Rollback();
            }
            throw;
        }
        finally
        {
            if (isNew)
            {
                transactionManager.RemoveCurrentTransaction();
            }
        }
    }

    #endregion
    
}
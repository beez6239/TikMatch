
namespace ContractsTasksRunner;

public interface ITaskRunner
{
    public Task RunTask(Func<Task> task, CancellationToken ct);
    public List<Task> GetRunningTask();
    public Task FlushAllTasks<T>(ICollection<Task> values, CancellationToken cts);

     public  Task<T?> RunTaskWithRetry<T>(Func<Task<T>> task,  TimeSpan delay, CancellationToken cts);

    //public Task<T> ExecuteWithDatabaseTransactionAsync<T>(Func<Task<T>> task);


}
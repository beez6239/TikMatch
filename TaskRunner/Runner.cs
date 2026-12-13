
using System.Collections.Concurrent;
using ContractsTasksRunner;
using Serilog;

namespace TaskRunners;

public class TaskRunner : ITaskRunner
{
    
    private readonly SemaphoreSlim Lock = new(1, 10);
    private readonly ConcurrentDictionary<Task, object> RunningTask = new();

    public async Task RunTask(Func<Task> task, CancellationToken ct)
    {
        await Lock.WaitAsync(ct);
        Task currentTask = null!;

        currentTask = Task.Run(async () =>
        {
            try
            {
                await task();

            }catch(OperationCanceledException)
            {
                  Log.Information("Task runner was stopped normally ");
            }
            catch (InvalidOperationException ex)
            {
                Log.Error(ex.ToString());
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
            finally
            {
                Lock.Release();
                RunningTask?.TryRemove(currentTask, out _);
            }
        }, CancellationToken.None);

        RunningTask.TryAdd(currentTask, currentTask.Id);
    }



    public List<Task> GetRunningTask()
    {
        return [.. RunningTask.Keys];
    }

    private void ClearAllTasks()
    {
        RunningTask.Clear();
    }


    public async Task FlushAllTasks<T>(ICollection<Task> values, CancellationToken cts)
    {
        var tasks = values.ToList();
        ClearAllTasks();

        if(tasks.Count == 0) return;
        try
        {
           await Task.WhenAll(tasks).WaitAsync(cts);

        }catch(Exception)
        {
            foreach(var task in tasks)
            {
                if(task.IsFaulted && task.Exception != null)
                {
                    foreach(var innerex in task.Exception.InnerExceptions)
                    {
                        Log.Error(innerex, $" Task with {task.Id} was faulted");
                    }
                }else if(task.IsCanceled)
                {
                    Log.Information($" Task with {task.Id} is canceled");
                }
            }
        }

    
    }

    public async Task<T?> RunTaskWithRetry<T>(Func<Task<T>> task,  TimeSpan delay, CancellationToken cts)
    {
        while (!cts.IsCancellationRequested)
        {
            try
            {
                var result = await task();

                return result;
            }
            catch (OperationCanceledException)
            {
                Log.Information("Recurring task was stopped normally ");
                break;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }

            try
            {
                 await Task.Delay(delay, cts);

            }catch(OperationCanceledException)
            {
                  Log.Information("Recurring task was stopped normally during delay pause");
                  break;
            }

        }
        return default;
    }
}

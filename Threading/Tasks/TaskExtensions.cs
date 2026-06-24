using AllVerge.SystemPrimitives.Collections;
using AllVerge.SystemPrimitives.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading.Tasks
{
    public static class TaskExtensions
    {
        /// <summary>
        /// Waits for the <paramref name="task"/> to complete.
        /// </summary>
        /// <param name="task"></param>
        public static void WaitForCompletion(this Task task)
        {
            task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// Indicates whether <paramref name="task"/> completed successfully; 
        /// if if did not, passes out the tasks <paramref name="asyncState"/> and an <paramref name="exception"/>, 
        /// which will be a TaskCanceledException is the task was cancelled.
        /// The caller must ensure that <paramref name="task"/> is completed before calling this method; 
        /// typically by calling from a continuation of the <paramref name="task"/>.
        /// </summary>
        /// <param name="task"></param>
        /// <param name="notSucessfulAction"></param>
        /// <returns>true if the task completed successfully.  Otherwise false.</returns>
        public static bool IsCompletedSuccessfully(this Task task, out object asyncState, out Exception exception)
        {
            if (!task.IsCompleted)

                throw new ArgumentException("Parameter must be a completed task.", nameof(task));

            if (task.IsCanceled)
            {
                asyncState = task.AsyncState;
                exception = new TaskCanceledException(task);

                return false;
            }

            if (task.IsFaulted)
            {
                asyncState = task.AsyncState;
                exception = task.Exception;

                return false;
            }

            asyncState = task.AsyncState;
            exception = null;

            return true;
        }

        /// <summary>
        /// Indicates whether <paramref name="task"/> completed successfully; 
        /// if if did not, asynchronously runs <paramref name="notSucessfulAction"/>
        /// passing the tasks AsyncState and any exception, which will be a <see cref="TaskCanceledException"/> 
        /// if the task was cancelled.
        /// Any exception raised by <paramref name="notSucessfulAction"/> will be ignored.
        /// The caller must ensure that <paramref name="task"/> is completed before calling this method; 
        /// typically by calling from a continuation of the <paramref name="task"/>.
        /// </summary>
        /// <param name="task"></param>
        /// <param name="notSucessfulAction"></param>
        /// <returns>true if the task completed successfully.  Otherwise false.</returns>
        public static bool IsCompletedSuccessfully(this Task task, Action<object, Exception> notSucessfulAction)
        {
            if (task.IsCompletedSuccessfully(out Object asyncState, out Exception exception))

                return true;

            Task.Run(() => notSucessfulAction(asyncState, exception));

            return false;
        }

        /// <summary>
        /// Sets the state of <paramref name="resultSource"/> to match the completed state of the <paramref name="task"/>.  
        /// The caller must ensure that that <paramref name="task"/> is completed; for instance by calling this method from the <paramref name="task"/>s continuation.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="task"></param>
        /// <param name="resultSource"></param>
        public static void Complete<TResult>(this Task<TResult> task, TaskCompletionSource<TResult> resultSource)
        {
            if (!task.IsCompleted)

                throw new ArgumentException("Parameter must be a completed task.", nameof(task));

            if (task.IsFaulted)

                resultSource.SetException(task.Exception);

            else if (task.IsCanceled)

                resultSource.SetCanceled();

            else

                resultSource.SetResult(task.Result);
        }

        /// <summary>
        /// Gets the set of completed tasks, when they are all completed.
        /// Does not throw an <see cref="AggregateException"/>.
        /// Useful to check the completion status of each task separately.
        /// </summary>
        /// <param name="tasks"></param>
        /// <returns></returns>
        public static Task<IEnumerable<Task>> WhenAllTasks(params Task[] tasks)
        {
            return (tasks as IEnumerable<Task>).WhenAllTasks();
        }

        /// <summary>
        /// Gets the set of completed tasks, when they are all completed.
        /// Does not throw any <see cref="Exception"/>, including <see cref="AggregateException"/>.
        /// Useful to check the completion status of each task separately.
        /// </summary>
        /// <param name="tasks"></param>
        /// <returns></returns>
        public static Task<IEnumerable<Task>> WhenAllTasks(this IEnumerable<Task> tasks)
        {
            TaskCompletionSource<IEnumerable<Task>> tcs =
                new TaskCompletionSource<IEnumerable<Task>>();

            int n = tasks.Count();
            int i = 0;

            tasks.ForEach(t =>
            {
                if (t.IsCompleted && Interlocked.Increment(ref i) == n) tcs.SetResult(tasks);
                else
                    t.ContinueWith(t =>
                    {
                        if (Interlocked.Increment(ref i) == n) tcs.SetResult(tasks);
                    });
            });

            return tcs.Task;
        }

        /// <summary>
        /// Gets the set of completed tasks, when they are all completed.
        /// Does not throw any <see cref="Exception"/>, including <see cref="AggregateException"/>.
        /// Useful to check the complettion status of each task separately.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="tasks"></param>
        /// <returns></returns>
        public static Task<IEnumerable<Task<TResult>>> WhenAllTasks<TResult>(params Task<TResult>[] tasks)
        {
            return (tasks as IEnumerable<Task<TResult>>).WhenAllTasks();
        }

        /// <summary>
        /// Gets the set of completed tasks, when they are all completed.
        /// Does not throw any <see cref="Exception"/>, including <see cref="AggregateException"/>.
        /// Useful to check the complettion status of each task separately.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="tasks"></param>
        /// <returns></returns>
        public static Task<IEnumerable<Task<TResult>>> WhenAllTasks<TResult>(this IEnumerable<Task<TResult>> tasks)
        {
            TaskCompletionSource<IEnumerable<Task<TResult>>> tcs = new TaskCompletionSource<IEnumerable<Task<TResult>>>();

            int n = tasks.Count();
            int i = 0;

            tasks.ForEach(t =>
            {
                if (t.IsCompleted && Interlocked.Increment(ref i) == n) tcs.SetResult(tasks);
                else
                    t.ContinueWith(t =>
                    {
                        if (Interlocked.Increment(ref i) == n) tcs.SetResult(tasks);
                    });
            });

            return tcs.Task;
        }

        /// <summary>        
        /// Prepares and returns a new <see cref="Task{TResult}"/> from <paramref name="task"/> and <paramref name="target"/>.  
        /// The target can always be obtained from the <see cref="Task.AsyncState"/> property, and from the 
        /// <see cref="Task{Result}.Result"/> property upon successful completion (and only then) of the task.
        /// This is useful in scenarios where it is necessary to always obtain the target reference, even when the task faults or is cancelled.
        /// If <paramref name="task"/> <see cref="Task.AsyncState"/> is not-null, then the <see cref="Task.AsyncState"/> of the new 
        /// <see cref="Task{TResult}"/> will contain a tuple (Object AsyncState, T target) of that state and the target.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="task"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static Task<T> CompleteWith<T>(this Task task, T target)
        {
            TaskCompletionSource<T> tcs;

            if (task.AsyncState == null)
            {
                tcs = new TaskCompletionSource<T>(target);
            }
            else
            {
                tcs = new TaskCompletionSource<T>((task.AsyncState, target));
            }

            task.ContinueWith(t =>
            {
                if (t.IsCanceled)
                    tcs.SetCanceled();
                else if (t.IsFaulted)
                    tcs.SetException(t.Exception);
                else
                    tcs.SetResult(target);
            });

            return tcs.Task;
        }

        /// <summary>
        /// Prepares and returns a completed <see cref="Task"/> whose <see cref="Task.AsyncState"/> is <paramref name="state"/>, 
        /// whilst invoking <paramref name="callback"/> as a continuation.
        /// </summary>
        /// <param name="callback"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public static Task CompleteWith(this AsyncCallback callback, object state)
        {
            var asyncResult = new TaskCompletionSource<VoidType>(state);

            asyncResult.Task.ContinueWith(t => callback(t));

            asyncResult.SetResult(new VoidType());

            return asyncResult.Task;
        }

        /// <summary>
        /// Gets a completed <see cref="Task{TResult}"/> whose <see cref="Task{TResult}.Result"/> and <see cref="Task{TResult}.AsyncState"/> 
        /// are set with <paramref name="result"/> and <paramref name="asyncState"/> repectively.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="result"></param>
        /// <param name="asyncState"></param>
        /// <returns></returns>
        public static Task<T> GetCompletedTask<T>(this T result, object asyncState = null)
        {
            TaskCompletionSource<T> tcs = asyncState == null ? new TaskCompletionSource<T>() : new TaskCompletionSource<T>(asyncState);

            tcs.SetResult(result);

            return tcs.Task;
        }

        /// <summary>
        /// Tries to find a state object of type <typeparamref name="TState"/> in the <see cref="Task.AsyncState"/> of a task; 
        /// The async state must contain an <see cref="TypeKeyedCollection{Object}"/>, possibly set when calling <see cref="ContinueUsingAsyncStateWith{TResult, NewResult}(Task{TResult}, Func{Task{TResult}, NewResult}, bool, object[])"/>.
        /// </summary>
        /// <typeparam name="TState"></typeparam>
        /// <param name="task"></param>
        /// <param name="asyncState"></param>
        /// <returns></returns>
        public static bool TryFindAsyncState<TState>(this Task task, out TState asyncState)
        {
            if (task.AsyncState is TypeKeyedCollection<object>)
            {
                TypeKeyedCollection<object> asyncStateCollection = (TypeKeyedCollection<object>)task.AsyncState;

                IEnumerable<TState> asyncStates = asyncStateCollection.FindAll<TState>();

                if (asyncStates.Count() > 0)
                {
                    asyncState = asyncStates.First();

                    return true;
                }
            }

            asyncState = default;

            return false;
        }

        /// <summary>
        /// Attempts to return the <paramref name="result"/> <typeparamref name="TResult"/>; If the <paramref name="task"/> is faulted or cancelled, 
        /// a corresponding exception is thrown instead.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="task"></param>
        public static TResult TryReturnResult<TResult>(this Task task, TResult result)
        {
            if (task.IsFaulted)

                throw task.Exception;

            else if (task.IsCanceled)

                throw new OperationCanceledException();

            else

                return result;
        }

        /// <summary>
        /// Attempts to return the <paramref name="task"/>.Result <typeparamref name="TResult"/>; If the <paramref name="task"/> is faulted or cancelled, 
        /// a corresponding exception is thrown instead.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="task"></param>
        public static TResult TryReturnResult<TResult>(this Task<TResult> task)
        {
            if (task.IsFaulted)

                throw task.Exception;

            else if (task.IsCanceled)

                throw new OperationCanceledException();

            else

                return task.Result;
        }

        /// <summary>
        /// Creates a continuation that executes when the target <see cref="Task{TResult}"/> completes.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="NewResult">The type of the result produced by the continuation.</typeparam>
        /// <param name="task"></param>
        /// <param name="continuationFunction">
        /// A function to run when the <see cref="Task{TResult}"/> completes. 
        /// When run, the function will be passed a task whose completion state mirrors that of the completed task, and whose <see cref="Task.AsyncState"/> is set to an <see cref="KeyedByTypeCollection{TItem}"/> containing the <paramref name="asyncState"/> collection.
        /// </param>
        /// <param name="continueAlways">
        /// When true, the continuation function is called regardless of the state of the completed task.  When false, the continuation function is only called when the state of the completed task is <see cref="TaskStatus.RanToCompletion"/>.
        /// </param>
        /// <param name="asyncState"></param>
        /// <returns>
        /// A new continuation <see cref="Task<typeparamref name="NewResult"/>"/>.  The <see cref="Task.AsyncState"/> property of the completed task will be propgated to the returned task.
        /// </returns>
        /// <exception cref="ArgumentNullException">The continuationFunction argument is null.</exception>
        public static Task<NewResult> ContinueUsingAsyncStateWith<TResult, NewResult>(this Task<TResult> task, Func<Task<TResult>, NewResult> continuationFunction, bool continueAlways, params object[] asyncState)
        {
            TaskCompletionSource<NewResult> newResultSource = new TaskCompletionSource<NewResult>(new TypeKeyedCollection<object>(asyncState));

            task.ContinueWith((t, s) =>
            {
                t.CoreContinueUsingAsyncStateWith(continuationFunction, (TaskCompletionSource<NewResult>)s, continueAlways);
            },
            newResultSource);

            return newResultSource.Task;
        }

        /// <summary>
        ///  Creates a continuation that executes when the target <see cref="Task{TResult}"/> completes.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <typeparam name="NewResult">The type of the result produced by the continuation.</typeparam>
        /// <param name="task"></param>
        /// <param name="continuationFunction">
        /// A function to run when the <see cref="Task{TResult}"/> completes. 
        /// When run, the function will be passed a task whose completion state mirrors that of the completed task, and whose <see cref="Task.AsyncState"/> is set to that of the completed task.
        /// </param>
        /// <param name="continueAlways">
        /// When true, the continuation function is called regardless of the state of the completed task.  When false (the default), the continuation function is only called when the state of the completed task is <see cref="TaskStatus.RanToCompletion"/>.
        /// </param>
        /// <returns>
        /// A new continuation <see cref="Task<typeparamref name="NewResult"/>"/>.  The <see cref="Task.AsyncState"/> property of the completed task will be propgated to the returned task.
        /// </returns>
        /// <exception cref="ArgumentNullException">The continuationFunction argument is null.</exception>
        public static Task<NewResult> ContinuePropogatingAsyncStateWith<TResult, NewResult>(this Task<TResult> task, Func<Task<TResult>, NewResult> continuationFunction, bool continueAlways = false)
        {
            TaskCompletionSource<NewResult> newResultSource = new TaskCompletionSource<NewResult>(task.AsyncState);

            task.ContinueWith((t, s) =>
            {
                t.CoreContinueUsingAsyncStateWith(continuationFunction, (TaskCompletionSource<NewResult>)s, continueAlways);
            },
            newResultSource);

            return newResultSource.Task;
        }

        private static void CoreContinueUsingAsyncStateWith<TResult, NewResult>(this Task<TResult> task, Func<Task<TResult>, NewResult> continuationFunction, TaskCompletionSource<NewResult> newResultSource, bool continueAlways)
        {
            if (continueAlways)
            {
                TaskCompletionSource<TResult> resultSource = new TaskCompletionSource<TResult>(newResultSource.Task.AsyncState);

                task.Complete(resultSource);

                try
                {
                    NewResult result = continuationFunction(resultSource.Task);

                    newResultSource.SetResult(result);
                }
                catch (Exception e)
                {
                    newResultSource.SetException(e);
                }
            }
            else
            {
                if (task.IsFaulted)

                    newResultSource.SetException(task.Exception);

                else if (task.IsCanceled)

                    newResultSource.SetCanceled();

                else
                {
                    TaskCompletionSource<TResult> resultSource = new TaskCompletionSource<TResult>(newResultSource.Task.AsyncState);

                    resultSource.SetResult(task.Result);

                    try
                    {
                        NewResult result = continuationFunction(resultSource.Task);

                        newResultSource.SetResult(result);
                    }
                    catch (Exception e)
                    {
                        newResultSource.SetException(e);
                    }
                }
            }
        }
    }
}

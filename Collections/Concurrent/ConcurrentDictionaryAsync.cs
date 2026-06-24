using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AllVerge.SystemPrimitives.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Collections.Concurrent
{
    public sealed class ConcurrentDictionaryAsync<TKey, TValue> where TValue : class
    {
        public ConcurrentDictionaryAsync() { }

        public const string CACHE_MISS = "Cache miss.";

        private ConcurrentDictionary<TKey, TaskCompletionSource<TValue>> map = 
            new ConcurrentDictionary<TKey, TaskCompletionSource<TValue>>();

        /// <summary>
        /// Gets a <see cref="Task{TResult}"/> from the internal cache for the given <paramref name="key"/> if one is found.
        /// If not, the <paramref name="valueFactory"/> method will be called with the <paramref name="key"/> to obtain a Task{TResult}
        /// which is saved in the cache for the given <paramref name="key"/>.  The task is returned and upon completion will reflect the completion state 
        /// of the factory task (with a TResult if the completion was successful).  If the task does not complete successfully, it will be ejected from the cache.  
        /// If called when such an ejection has just occurred the returned task may reflect a <see cref="KeyNotFoundException"/> with message <see cref="CACHE_MISS"/>.  
        /// The method may be retried in that case.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Task<TValue> GetOrAddAsync(TKey key, Func<TKey, Task<TValue>> valueFactory)
        {
            TaskCompletionSource<TValue> tcs;
            bool hadValue = false;
            int retryCount = 0;

            while (!hadValue && retryCount++ < 3)
            {
                if ((hadValue = TryGetValue(key, out tcs)) || ThrowIfArgumentNull(valueFactory, nameof(valueFactory)) && map.TryAdd(key, tcs))
                {
                    if (!hadValue)
                    {
                        tcs.Task.ContinueWith(t =>
                        {
                            if (t.IsFaulted || t.IsCanceled)

                                map.TryRemove(key, out _);
                        });

                        valueFactory(key).ContinueWith(t =>
                        {
                            t.Complete(tcs);
                        });
                    }

                    return tcs.Task;
                }
            }

            return Task.FromException<TValue>(new KeyNotFoundException(CACHE_MISS));
        }

        /// <summary>
        /// If the value is found for <paramref name="key"/>, true is returned.  Otherwise, a new value is created and returned via <paramref name="tcs"/>, and false is returned.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="tcs"></param>
        /// <returns></returns>
        private bool TryGetValue(TKey key, out TaskCompletionSource<TValue> tcs)
        {
            if (map.TryGetValue(key, out tcs))

                return true;

            tcs = new TaskCompletionSource<TValue>();

            return false;
        }

        /// <summary>
        /// Removes and returns a <see cref="Task{TResult}"/> from the internal cache for the key if one is found.  
        /// If not, the returned task will reflect a <see cref="KeyNotFoundException"/> with message <see cref="CACHE_MISS"/>.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Task<TValue> RemoveAsync(TKey key)
        {
            ThrowIfArgumentNull(key, nameof(key));

            if (this.map.TryRemove(key, out TaskCompletionSource<TValue> tcs))
                
                return tcs.Task;

            return Task.FromException<TValue>(new KeyNotFoundException(CACHE_MISS));
        }

        private static bool ThrowIfArgumentNull(object argument, string argumentName)
        {
            if (argument == null)

                throw new ArgumentNullException(argumentName);

            return true;
        }
    }
}

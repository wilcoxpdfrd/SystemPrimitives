using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading
{
    public sealed class Singleton<T> where T : class
    {
        private static SemaphoreSlim syncRoot = new SemaphoreSlim(1);

        private static volatile Task<T> singleton;

        public static Task<T> GetValueAsync()
        {
            if (singleton != null) return singleton;
            {
                syncRoot.Wait();
                try
                {
                    if (singleton != null) return singleton;
                    {
                        return singleton = ValueFactory();
                    }
                }
                finally
                {
                    syncRoot.Release();
                }
            }
        }

        public static Func<Task<T>> ValueFactory { get; set; }
    }

    public sealed class Singleton<T, U> where T : class
    {
        private static SemaphoreSlim syncRoot = new SemaphoreSlim(1);

        private static volatile Dictionary<U, Task<T>> singleton = new Dictionary<U, Task<T>>();

        public static Task<T> GetValueAsync(U input)
        {
            if (singleton.TryGetValue(input, out var result)) return result;
            syncRoot.Wait();
            try
            {
                if (singleton.TryGetValue(input, out result)) return result;
                {
                    var value = ValueFactory(input);
                    singleton.Add(input, value);
                    return value;
                }
            }
            finally
            {
                syncRoot.Release();
            }
        }

        public static Func<U, Task<T>> ValueFactory { get; set; }
    }
}

using AllVerge.SystemPrimitives.Threading;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Collections.Generic
{
    /// <summary>
    /// A blocking collection that exposes a <see cref="WaitUntilReachedCapacity"/> Task property that completes when the collection is at capacity.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AwaitableBlockingCollection<T> : IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, ICollection, IDisposable
    {
        private const int ADD_TIMEOUT = 100;
        private BlockingCollection<T> innerCollection;
        private TaskCompletionSource<IEnumerable<T>> reachedCapacity = 
            new TaskCompletionSource<IEnumerable<T>>();
        private bool disposedValue;

        /// <summary>
        /// Initializes a new instance of the <see cref="AwaitableBlockingCollection{T}"/> class with the specified upper-bound <paramref name="capacity"/>.
        /// </summary>
        /// <param name="capacity"></param>
        /// <exception cref="ArgumentOutOfRangeException">The capacity is not a positive value.</exception>
        public AwaitableBlockingCollection(int capacity) : this(capacity, null) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AwaitableBlockingCollection{T}"/> class with the specified upper-bound <paramref name="capacity"/>, 
        /// and <paramref name="values"/>.  If the <paramref name="values"/> Count exceeds <paramref name="capacity"/>, the excess values will be ignored.
        /// </summary>
        /// <param name="capacity"></param>
        /// <param name="values"></param>
        /// <exception cref="ArgumentOutOfRangeException">The capacity is not a positive value.</exception>
        public AwaitableBlockingCollection(int capacity, IList<T> values)
        {
            this.innerCollection = new BlockingCollection<T>(capacity);
            if (values != null)
            {
                values.Aggregate(this, (a, value) => { a.TryAdd(value); return a; });
            }
        }

        public int Capacity => this.innerCollection.BoundedCapacity;

        public int Count => this.innerCollection.Count;

        public bool IsReadOnly => this.innerCollection.IsAddingCompleted;

        bool ICollection.IsSynchronized => ((ICollection)innerCollection).IsSynchronized;

        object ICollection.SyncRoot => ((ICollection)innerCollection).SyncRoot;

        /// <summary>
        /// Returns a task that completes when the collection has reached capacity.
        /// </summary>
        /// <returns></returns>
        public Task<IEnumerable<T>> WaitUntilReachedCapacity()
        {
            return this.reachedCapacity.Task.ContinueWith(t => (IEnumerable<T>)t.Result.Aggregate(new List<T>(), (l, i) => { l.Add(i); return l; }));
        }

        public bool TryAdd(T item)
        {
            bool added = this.innerCollection.TryAdd(item, ADD_TIMEOUT);
            if (added)
            {
                if (Count == Capacity)
                {
                    if (reachedCapacity.TrySetResult(this.innerCollection))
                        innerCollection.CompleteAdding();
                }
                return true;
            }
            else
                return false;
        }

        public bool TryRemove(out T item)
        {
            if (this.innerCollection.TryTake(out item))
            {
                return true;
            }

            return false;
        }

        public void Clear()
        {
            if (!this.IsReadOnly)
                this.innerCollection.CompleteAdding();
            while (this.Count > 0)
                this.TryRemove(out _);
        }

        public bool Contains(T item)
        {
            return this.innerCollection.ToArray().Contains(item);
        }

        void ICollection.CopyTo(Array array, int index)
        {
            ((ICollection)innerCollection).CopyTo(array, index);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public IEnumerator<T> GetEnumerator()
        {
            return this.innerCollection.GetConsumingEnumerable().GetEnumerator();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    this.Clear();
                    this.innerCollection.Dispose();
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~EventCollection()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}

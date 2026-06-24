using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace AllVerge.SystemPrimitives.Collections.Concurrent
{
    public abstract class ConcurrentKeyedCollection<K, T> : ConcurrentDictionary<K, T>, IEnumerable<T>
    {
        protected ConcurrentKeyedCollection()
        {
        }

        protected ConcurrentKeyedCollection(IEnumerable<KeyValuePair<K, T>> collection) : base(collection)
        {
        }

        protected ConcurrentKeyedCollection(IEnumerable<KeyValuePair<K, T>> collection, IEqualityComparer<K> comparer) : base(collection, comparer)
        {
        }

        protected ConcurrentKeyedCollection(IEqualityComparer<K> comparer) : base(comparer)
        {
        }

        protected ConcurrentKeyedCollection(int concurrencyLevel, IEnumerable<KeyValuePair<K, T>> collection, IEqualityComparer<K> comparer) : base(concurrencyLevel, collection, comparer)
        {
        }

        protected ConcurrentKeyedCollection(int concurrencyLevel, int capacity) : base(concurrencyLevel, capacity)
        {
        }

        protected ConcurrentKeyedCollection(int concurrencyLevel, int capacity, IEqualityComparer<K> comparer) : base(concurrencyLevel, capacity, comparer)
        {
        }

        /// <summary>When overridden in a derived class, gets the key for a specified item.</summary>
        /// <returns>The key of type K for the specified <paramref name="item" /> of type <paramref name="T" />.</returns>
        /// <param name="item">The item of type <paramref name="T" /> whose key is being retrieved.</param>
        protected abstract K GetKeyForItem(T item);

        /// <summary>Returns a value that indicates whether the collection contains an item with a specified key.</summary>
        /// <returns>true if the collection contains an item with the key specified; otherwise, false.</returns>
        /// <param name="key">The key of type <paramref name="K" /> being tested for.</param>
        public bool Contains(K key)
        {
            return this.ContainsKey(key);
        }

        /// <summary>Adds an item to the thread-safe collection.</summary>
        /// <param name="item">The element to be added to the collection.</param>
        /// <exception cref="T:System.ArgumentException">The value set is null or is not of the correct generic type <paramref name="T" /> for the collection.</exception>
        public void AddOrUpdate(T item)
        {
            K key = this.GetKeyForItem(item);

            this.AddOrUpdate(key, item, (k, t) => item);
        }

        /// <summary>Attempts to add an item with a specified key in the collection and returns a value that indicates whether the item was added.</summary>
        /// <returns>true if an item with the specified key was udpated; otherwise, false.</returns>
        /// <param name="key">The key of the item to be updated.</param>
        public bool Add(T item)
        {
            K key = GetKeyForItem(item);

            return this.TryAdd(key, item);
        }

        /// <summary>Attempts to update an item with a specified key in the collection and returns a value that indicates whether the item was updated.</summary>
        /// <returns>true if an item with the specified key was udpated; otherwise, false.</returns>
        /// <param name="key">The key of the item to be updated.</param>
        public bool Update(T item)
        {
            K key = GetKeyForItem(item);

            T value;

            if (this.TryGetValue(key, out value))
            {
                return this.TryUpdate(key, item, value);
            }

            return false;
        }

        /// <summary>Attempts to remove an item with a specified key from the collection and returns a value that indicates whether an item was removed.</summary>
        /// <returns>true if an item with the specified key was removed; otherwise, false.</returns>
        /// <param name="key">The key of the item to be removed.</param>
        public bool Remove(K key)
        {
            T item;

            return this.TryRemove(key, out item);
        }

        /// <summary>Attempts to remove an item from the collection and returns a value that indicates whether the item was removed.</summary>
        /// <returns>true if an item with the specified key was removed; otherwise, false.</returns>
        /// <param name="item">The item to be removed.</param>
        public bool Remove(T item)
        {
            K key = GetKeyForItem(item);

            return this.TryRemove(key, out item);
        }

        private new T AddOrUpdate(K key, Func<K, T> addValueFactory, Func<K, T, T> updateValueFactory)
        {
            return base.AddOrUpdate(key, addValueFactory, updateValueFactory);
        }

        private new T AddOrUpdate(K key, T addValue, Func<K, T, T> updateValueFactory)
        {
            return base.AddOrUpdate(key, addValue, updateValueFactory);
        }

        private new bool ContainsKey(K key)
        {
            return base.ContainsKey(key);
        }

        public IEnumerable<T> GetEnumerable()
        {
            return (IEnumerable<T>)this;
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            IEnumerator<KeyValuePair<K, T>> enumerator = this.GetEnumerator();

            while (enumerator.MoveNext())
            {
                yield return enumerator.Current.Value;
            }
        }

        private new IEnumerator<KeyValuePair<K, T>> GetEnumerator()
        {
            return base.GetEnumerator();
        }

        private new T GetOrAdd(K key, T value)
        {
            return base.GetOrAdd(key, value);
        }

        private new T GetOrAdd(K key, Func<K, T> valueFactory)
        {
            return base.GetOrAdd(key, valueFactory);
        }

        private new bool TryAdd(K key, T value)
        {
            return base.TryAdd(key, value);
        }

        private new bool TryGetValue(K key, out T value)
        {
            return base.TryGetValue(key, out value);
        }

        private new bool TryRemove(K key, out T value)
        {
            return base.TryRemove(key, out value);
        }

        private new bool TryUpdate(K key, T newValue, T comparisonValue)
        {
            return base.TryUpdate(key, newValue, comparisonValue);
        }
    }
}

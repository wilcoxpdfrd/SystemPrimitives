using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    /// <summary>
    /// Implements a dictionary having generically parameteritized typed keys and values, 
    /// suitable to wrap a dictionary implementing <see cref="IDictionary"/>, 
    /// whose keys and values are <see cref="Object"/> types.
    /// </summary>
    public class TypedDictionary<TKey, TValue> :
        IDictionary<TKey, TValue>,
        IDictionary,
        IEnumerable,
        ICollection
    {
        private IDictionary dictionary;

        public TypedDictionary()
        {
            this.dictionary = new Dictionary<TKey, TValue>();
        }

        /// <summary>
        /// 
        /// </summary>
        public TypedDictionary(IDictionary dictionary)
        {
            this.dictionary = dictionary;
        }

        /// <summary>
        /// Gets or sets the value associated with the specified key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public TValue this[TKey key]
        {
            get
            {
                return (TValue)this.dictionary[key];
            }

            set
            {
                this.dictionary[key] = value;
            }
        }

        object IDictionary.this[object key]
        {
            get
            {
                return this[(TKey)key];
            }

            set
            {
                this[(TKey)key] = (TValue)value;
            }
        }

        /// <summary>
        /// Gets the number of key/value pairs contained in the <see cref="TypedDictionary{TKey, TValue}"/>
        /// </summary>
        public int Count
        {
            get
            {
                return this.dictionary.Count;
            }
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
        {
            get
            {
                return this.dictionary.IsReadOnly;
            }
        }

        ICollection<TKey> IDictionary<TKey, TValue>.Keys
        {
            get
            {
                return (ICollection<TKey>)this.dictionary.Keys.Cast<TKey>();
            }
        }

        ICollection<TValue> IDictionary<TKey, TValue>.Values
        {
            get
            {
                return (ICollection<TValue>)this.dictionary.Values.Cast<TValue>();
            }
        }

        bool IDictionary.IsFixedSize
        {
            get
            {
                return this.dictionary.IsFixedSize;
            }
        }

        bool IDictionary.IsReadOnly
        {
            get
            {
                return this.dictionary.IsReadOnly;
            }
        }

        bool ICollection.IsSynchronized
        {
            get
            {
                return this.dictionary.IsSynchronized;
            }
        }

        ICollection IDictionary.Keys
        {
            get
            {
                return this.dictionary.Keys;
            }
        }

        object ICollection.SyncRoot
        {
            get
            {
                return this.dictionary.SyncRoot;
            }
        }

        ICollection IDictionary.Values
        {
            get
            {
                return this.dictionary.Values;
            }
        }

        int ICollection<KeyValuePair<TKey, TValue>>.Count
        {
            get
            {
                return this.dictionary.Count;
            }
        }

        TValue IDictionary<TKey, TValue>.this[TKey key]
        {
            get
            {
                return (TValue)this.dictionary[key];
            }

            set
            {
                this.dictionary[key] = value;
            }
        }

        void IDictionary.Add(object key, object value)
        {
            this.Add((TKey)key, (TValue)value);
        }

        void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
        {
            this.Add(key, value);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
        {
            this.Add(item.Key, item.Value);
        }

        /// <summary>
        /// Adds the specified key and value to the dictionary.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add(TKey key, TValue value)
        {
            this.dictionary.Add(key, value);
        }

        /// <summary>
        /// Removes all keys and values from the <see cref="TypedDictionary{TKey, TValue}"/>.
        /// </summary>
        public void Clear()
        {
            this.dictionary.Clear();
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
        {
            return this.ContainsKey(item.Key) && this[item.Key].Equals(item.Value);
        }

        /// <summary>
        /// Determines whether the <see cref="TypedDictionary{TKey, TValue}" /> contains the specified key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ContainsKey(TKey key)
        {
            return this.dictionary.Contains(key);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            this.dictionary.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the <see cref="TypedDictionary{TKey, TValue}" />.
        /// </summary>
        /// <returns></returns>
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return new TypedDictionaryEnumerator(this.dictionary);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
        {
            if (this.Contains(item))
            {
                this.dictionary.Remove(item.Key);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes the value with the specified key from the <see cref="TypedDictionary{TKey, TValue}" />.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(TKey key)
        {
            if (this.ContainsKey(key))
            {
                this.dictionary.Remove(key);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetValue(TKey key, out TValue value)
        {
            if (this.ContainsKey(key))
            {
                value = this[key];

                return true;
            }

            value = default(TValue);

            return false;
        }

        void IDictionary.Clear()
        {
            this.dictionary.Clear();
        }

        bool IDictionary.Contains(object key)
        {
            return this.ContainsKey((TKey)key);
        }

        void ICollection.CopyTo(Array array, int index)
        {
            this.dictionary.CopyTo(array, index);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        IDictionaryEnumerator IDictionary.GetEnumerator()
        {
            return ((IDictionary)this.dictionary).GetEnumerator();
        }

        void IDictionary.Remove(object key)
        {
            this.Remove((TKey)key);
        }

        private class TypedDictionaryEnumerator : IEnumerator<KeyValuePair<TKey, TValue>>
        {
            private IDictionaryEnumerator dictionaryEnumerator;

            public TypedDictionaryEnumerator(IDictionary dictionary)
            {
                this.dictionaryEnumerator = dictionary.GetEnumerator();
            }

            public KeyValuePair<TKey, TValue> Current
            {
                get
                {
                    DictionaryEntry entry = this.dictionaryEnumerator.Entry;

                    return new KeyValuePair<TKey, TValue>((TKey)entry.Key, (TValue)entry.Value);
                }
            }

            object IEnumerator.Current
            {
                get
                {
                    return this.Current;
                }
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                return this.dictionaryEnumerator.MoveNext();
            }

            public void Reset()
            {
                this.dictionaryEnumerator.Reset();
            }
        }
    }
}
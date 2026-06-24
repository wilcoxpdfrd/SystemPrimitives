using rm.Trie;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public class TrieKeyedDictionary<TValue> : TrieKeyedDictionary<String, TValue>
    {
        public TrieKeyedDictionary() : base(k => k)
        {
        }

        public TrieKeyedDictionary(IDictionary<String, TValue> items) : base(k => k, items)
        {
        }

    }

    public class TrieKeyedDictionary<TKey, TValue> : IDictionary<TKey, TValue>
    {
        Func<String, TKey> keyMap;
        TrieMap<TValue> map;

        public TrieKeyedDictionary(Func<String, TKey> keyMap) : base()
        {
            this.keyMap = keyMap;
            this.map = new TrieMap<TValue>();
        }

        public TrieKeyedDictionary(Func<String, TKey> keyMap, IDictionary<TKey, TValue> items) : base()
        {
            this.keyMap = keyMap;
            this.map = new TrieMap<TValue>();

            foreach (KeyValuePair<TKey, TValue> item in items)
            {
                this.Add(item);
            }
        }

        public TValue this[TKey key]
        {
            get
            {
                if (this.ContainsKey(key))
                
                    return this.map.ValueBy(key.ToString());

                throw new KeyNotFoundException($"Key not found: {key}");
            }
            set
            {
                string _key = key.ToString();
                if (this.map.HasKey(_key))
                    this.map.Remove(_key);
                this.map.Add(_key, value);
            }
        }

        public ICollection<TKey> Keys => (ICollection<TKey>)this.map.Keys().Select(k => this.keyMap(k)).ToList();

        public ICollection<TValue> Values => (ICollection<TValue>)this.map.Values().ToList();

        public int Count => this.Values.Count;

        public bool IsReadOnly => false;

        public void Add(TKey key, TValue value)
        {
            if (key == null)

                throw new ArgumentNullException(nameof(key), $"Argument cannt be null");

            if (value == null)

                throw new ArgumentNullException(nameof(value), $"Argument cannt be null");

            this.map.Add(key.ToString(), value);
        }

        public void Add(KeyValuePair<TKey, TValue> item)
        {
            this.Add(item.Key, item.Value);
        }

        public void Clear()
        {
            this.map.Clear();
        }

        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            return this.TryGetValue(item.Key, out TValue value) && item.Value.Equals(value);
        }

        public bool ContainsKey(TKey key)
        {
            if (key == null)
            
                throw new ArgumentNullException(nameof(key), $"Argument cannt be null");

            return this.map.HasKey(key.ToString());
        }

        public bool ContainsKeyPrefix(TKey key)
        {
            if (key == null)

                throw new ArgumentNullException(nameof(key), $"Argument cannt be null");

            return this.map.HasKeyPrefix(key.ToString());
        }

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            this.map.KeyValuePairs().Select(p => new KeyValuePair<TKey, TValue>(this.keyMap(p.Key), p.Value)).ToArray().CopyTo(array, arrayIndex);
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return this.map.KeyValuePairs().Select(p => new KeyValuePair<TKey, TValue>(this.keyMap(p.Key), p.Value)).GetEnumerator();
        }

        public bool Remove(TKey key)
        {
            if (this.ContainsKey(key))
            {
                this.map.Remove(key.ToString());

                return true;
            }

            return false;
        }

        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return this.Remove(item.Key);
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (this.ContainsKey(key))
            {
                value = this.map.ValueBy(key.ToString());

                return true;
            }

            value = default(TValue);

            return false;
        }

        public bool TryGetKeyValuesByPrefix(TKey key, out IEnumerable<KeyValuePair<TKey, TValue>> items)
        {
            if (this.ContainsKeyPrefix(key))
            {
                items = this.map.KeyValuePairsBy(key.ToString()).Select(p => new KeyValuePair<TKey, TValue>(this.keyMap(p.Key), p.Value));

                return true;
            }

            items = default(IEnumerable<KeyValuePair<TKey, TValue>>);

            return false;
        }

        public bool TryGetValueByPrefix(TKey key, out TValue value)
        {
            if (this.ContainsKeyPrefix(key))
            {
                IEnumerable<KeyValuePair<String, TValue>> items = this.map.KeyValuePairsBy(key.ToString());

                if (items.Count() > 0)
                {
                    value = items.OrderBy(i => i.Key.Length).Last().Value;

                    return true;
                }
            }

            value = default(TValue);

            return false;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}

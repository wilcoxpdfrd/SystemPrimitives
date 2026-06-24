using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Collections
{
    public abstract class FixableKeyedCollection<TKey, TItem> : FixableCollection<TItem>
    {
        private Dictionary<TKey, int> keyMap;

        protected FixableKeyedCollection() : 
            this(Fixable.FixOnRead, null, null)
        { }

        protected FixableKeyedCollection(Fixable fixable) :
            this(fixable, null, null)
        { }

        protected FixableKeyedCollection(IEqualityComparer<TKey> keyEqualityComparer, IEqualityComparer<TItem> itemEqualityComparer) : 
            this(Fixable.FixOnRead, keyEqualityComparer, itemEqualityComparer)
        { }

        protected FixableKeyedCollection(Fixable fixable, IEqualityComparer<TKey> keyEqualityComparer, IEqualityComparer<TItem> itemEqualityComparer) :
            base(fixable, new ItemEqualityOnlyComparer(itemEqualityComparer))
        {
            if (keyEqualityComparer == null)
                this.keyMap = new Dictionary<TKey, int>();
            else
                this.keyMap = new Dictionary<TKey, int>(keyEqualityComparer);
        }

        public TItem this[TKey key]
        {
            get
            {
                if (key == null)
                {
                   throw new ArgumentNullException(nameof(key));
                }
                if (this.keyMap.ContainsKey(key))
                {
                    return base[this.keyMap[key]];
                }
                throw new KeyNotFoundException();
            }
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this.keyMap.Clear();
        }

        public bool Contains(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            return this.keyMap.ContainsKey(key);
        }

        protected override bool OnAllowItemIndexChange(TItem item, int fromIndex, int toIndex)
        {
            TKey key = this.GetKeyForItem(item);

            if (toIndex < 0) // removing item ...
            {
                if (this.keyMap[key] == fromIndex)

                    this.keyMap.Remove(key);

                else

                    throw new ArgumentException(
                        nameof(fromIndex), 
                        ASPR.Format(ASPR.Collection_RemoveItemAtIndexOutOfRange, new object[]
                        {
                            fromIndex,
                        })
                    );
            }
            else if (fromIndex < 0) // inserting item
            {
                // but if key already exists, try merging instead, and return false if successful;

                if (this.keyMap.ContainsKey(key))
                {
                    if (TryMergeInsertedItem(base.Items[keyMap[key]], item))

                        return false;

                    throw new ArgumentException(
                        ASPR.Format(ASPR.Collection_InsertItemKeyAlreadyExists, new object[]
                        {
                            key.ToString(),
                        }),
                        nameof(item)
                    );
                }
                else

                    this.keyMap.Add(key, toIndex);
            }
            else // updating item
            {
                if (this.keyMap[key] == fromIndex)

                    this.keyMap[key] = toIndex;

                else

                    throw new ArgumentException(
                        nameof(fromIndex),
                        ASPR.Format(ASPR.Collection_SetItemAtIndexOutOfRange, new object[]
                        {
                            fromIndex,
                        })
                    );
            }

            return true;
        }

        protected virtual bool TryMergeInsertedItem(TItem existingItem, TItem insertedItem)
        {
            return false;
        }

        private bool ContainsItem(TItem item)
        {
            return base.Contains(item);
        }

        protected abstract TKey GetKeyForItem(TItem item);

        public bool Remove(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (this.keyMap.ContainsKey(key))
            {
                base.RemoveItem(this.keyMap[key]);

                return true;
            }

            return false;
        }

        public new void PutItems(params TItem[] items)
        {
            foreach (TItem item in items)

                PutItem(item);
        }

        public new void PutItem(TItem item)
        {
            TKey key = this.GetKeyForItem(item);

            if (this.keyMap.ContainsKey(key))
            {
                int index = this.keyMap[key];

                this.SetItem(index, item);
            }
            else

                this.Add(item);
        }

        private class ItemEqualityOnlyComparer : ICollectionItemComparer<TItem>
        {
            private IEqualityComparer<TItem> itemEqualityComparer;

            public ItemEqualityOnlyComparer(IEqualityComparer<TItem> itemEqualityComparer)
            {
                this.itemEqualityComparer = itemEqualityComparer;
            }

            public int Compare(TItem x, TItem y)
            {
                throw new NotImplementedException(nameof(Compare));
            }

            public bool Equals(TItem x, TItem y)
            {
                return itemEqualityComparer.Equals(x, y);
            }

            public int GetHashCode(TItem obj)
            {
                return itemEqualityComparer.GetHashCode(obj);
            }
        }
    }
}

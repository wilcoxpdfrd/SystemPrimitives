using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public class FixableCollection<T> : Collection<T>, IList<T>, IList, IFixable
    {
        private String collectionTypeName;
        private Fixed @fixed;
        private ICollectionItemComparer<T> collectionItemComparer;

        public FixableCollection() : 
            this(null) { }

        public FixableCollection(ICollectionItemComparer<T> collectionItemComparer) :
            this(Fixable.FixOnRead, collectionItemComparer)
        { }

        public FixableCollection(Fixable fixable, ICollectionItemComparer<T> collectionItemComparer) :
            base()
        {
            SetLocalFields(fixable, collectionItemComparer);
        }

        public FixableCollection(IEnumerable<T> items, ICollectionItemComparer<T> collectionItemComparer) :
            this(Fixable.FixOnRead, items, collectionItemComparer)
        {
        }

        public FixableCollection(Fixable fixable, IEnumerable<T> items, ICollectionItemComparer<T> collectionItemComparer) :
            base()
        {
            this.SetLocalFields(fixable, collectionItemComparer, items);
        }

        private void SetLocalFields(Fixable fixable, ICollectionItemComparer<T> collectionItemComparer, IEnumerable<T> items = null)
        {
            this.collectionTypeName = this.GetType().Name;
            this.collectionItemComparer = collectionItemComparer ?? CompareHelpers.CreateDefaultCollectionItemComparer<T>();
            this.@fixed = Fixed.Create(fixable);
            if (items != null)
                using (this.@fixed.GetNotFixedCriticalRegion())
                {
                    foreach (T item in items)
                        this.Add(item);
                }
        }

        IFixed IFixable.Fixed
        {
            get => this.Fixed;
        }

        protected Fixed Fixed
        {
            get
            {
                return this.@fixed;
            }
        }

        public string CollectionTypeName { get => this.collectionTypeName; }

        bool ICollection<T>.IsReadOnly
        {
            get
            {
                return this.IsReadOnly;
            }
        }

        protected bool IsReadOnly
        {
            get
            {
                return !this.Fixed.IsWriteable;
            }
        }

        /// <summary>
        /// Protected <see cref="Count"/> accessor (bypasses Fixable checks).
        /// </summary>
        protected int GetCount() => base.Count;

        public new int Count
        {
            get
            {
                this.@fixed.OnRead();

                return base.Count;
            }
        }

        public new T this[int index]
        {
            get
            {
                this.@fixed.OnRead();

                return base[index];
            }
            set
            {
                this.ThrowIfNotCollectionWriteable();

                base[index] = value;
            }
        }

        object IList.this[int index]
        {
            get
            {
                return this[index];
            }
            set
            {
                this[index] = CastValue(value);
            }
        }

        void IFixable.SetFixed(bool? isFixed)
        {
            this.SetFixed(isFixed);
        }

        protected virtual void SetFixed(bool? fix = true)
        {
            this.@fixed.SetFixed(fix);

            if (typeof(IFixable).IsAssignableFrom(typeof(T)))
            {
                foreach (T item in this)

                    (item as IFixable).SetFixed(fix);
            }
        }

        protected override void ClearItems()
        {
            this.ThrowIfNotCollectionWriteable();

            base.ClearItems();
        }

        public new void CopyTo(T[] array, int index)
        {
            this.@fixed.OnRead();

            base.CopyTo(array, index);
        }

        public new IEnumerator<T> GetEnumerator()
        {
            this.@fixed.OnRead();

            return base.GetEnumerator();
        }

        /// <summary>
        /// Protected accessor (bypasses Fixable checks).
        /// </summary>
        protected IEnumerable<T> GetEnumerable()
        {
            return new Enumerable(base.GetEnumerator);
        }

        public new bool Contains(T item)
        {
            this.@fixed.OnRead();

            return base.Contains(item);
        }

        /// <summary>
        /// Protected <see cref="Contains"/> accessor (bypasses Fixable checks ...)
        /// </summary>
        protected bool GetContains(T item) => base.Contains(item);

        public new int IndexOf(T item)
        {
            this.@fixed.OnRead();

            return base.IndexOf(item);
        }

        /// <summary>
        /// Protected <see cref="IndexOf"/> accessor (bypasses Fixable checks ...)
        /// </summary>
        protected int GetIndexOf(T item) => base.IndexOf(item);

        public int ComparedIndexOf(T item)
        {
            return this.FindIndex(i => collectionItemComparer.Compare(i, item) == 0);
        }

        public void PutItems(params T[] items)
        {
            foreach (T item in items)

                PutItem(item);
        }

        public void PutItem(T item)
        {
            int index = ComparedIndexOf(item);

            if (index < 0)

                base.Add(item);

            else

                base.SetItem(index, item);
        }

        public void AddRange(IEnumerable<T> items)
        {
            foreach (T item in items)

                this.Add(item);
        }

        public void InsertRange(int index, IEnumerable<T> items)
        {
            throw new NotImplementedException(nameof(InsertRange));
        }

        /// <summary>
        /// Inserts <paramref name="item"/> at the head of the items collection 
        /// (Use <seealso cref="Collection.Add"/> to insert <paramref name="item"/>
        /// at the end of the items collection.
        /// </summary>
        /// <param name="item"></param>
        public void InsertItem(T item)
        {
            base.Insert(0, item);
        }

        protected override void InsertItem(int index, T item)
        {
            this.ThrowIfNotCollectionWriteable();

            if (this.OnAllowItemIndexChange(item, -1, index))
            {
                base.InsertItem(index, item);

                for (int i = index + 1; i < base.Count; i++)

                    this.OnAllowItemIndexChange(this[i], i - 1, i);
            }
        }

        protected override void RemoveItem(int index)
        {
            this.ThrowIfNotCollectionWriteable();

            T item;

            if (index >= 0 && index < this.Count)

                item = this[index];

            else

                item = default(T);

            if (this.OnAllowItemIndexChange(item, index, -1))
            {
                base.RemoveItem(index);

                for (int i = index; i < this.Count; i++)

                    this.OnAllowItemIndexChange(this[i], i + 1, i);
            }
        }

        protected override void SetItem(int index, T item)
        {
            this.ThrowIfNotCollectionWriteable();

            if (this.OnAllowItemIndexChange(item, index, index))

                base.SetItem(index, item);
        }

        protected virtual bool TrySetItem(int index, T item)
        {
            if (0 <= index && index < this.Count())
            {
                this.SetItem(index, item);

                return true;
            }

            return false;
        }

        protected virtual bool OnAllowItemIndexChange(T item, int fromIndex, int toIndex)
        {
            return true;
        }

        void ICollection.CopyTo(Array array, int index)
        {
            this.CopyTo(array.Cast<T>().ToArray(), index);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        int IList.Add(object value)
        {
            this.Add(CastValue(value));

            return base.Count - 1;
        }

        bool IList.Contains(object value)
        {
            T v = CastValue(value);

            return this.GetContains(v);
        }

        int IList.IndexOf(object value)
        {
            T v = CastValue(value);

            return this.GetIndexOf(v);
        }

        void IList.Insert(int index, object value)
        {
            T v = CastValue(value);

            this.Insert(index, v);
        }

        void IList.Remove(object value)
        {
            T v = CastValue(value);

            this.Remove(v);
        }

        private static T CastValue(object value)
        {
            if (value == null)
            {
                if (default(T) != null)

                    throw new ArgumentNullException(nameof(value));

                return default(T);
            }

            try
            {
                return (T)((object)value);
            }
            catch (InvalidCastException)
            {
                throw new ArgumentException(
                    ASPR.Format(ASPR.Arg_WrongType, new object[]
                    {
                        value,
                        typeof(T)
                    }), 
                    nameof(value)
                );
            }
        }

        protected void ThrowIfNotCollectionWriteable()
        {
            if (!this.@fixed.IsWriteable)
            {
                throw new MemberAccessException($"{ASPR.CollectionReadOnly} [{this.CollectionTypeName}]");
            }
        }

        public override int GetHashCode()
        {
            return this.GetItemsHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj is FixableCollection<T>)
            {
                return this.ItemsEqual(obj as FixableCollection<T>, this.collectionItemComparer);
            }

            return base.Equals(obj);
        }

        private class Enumerable : IEnumerable<T>
        {
            Func<IEnumerator<T>> getEnumeratorFunc;

            public Enumerable(Func<IEnumerator<T>> getEnumeratorFunc)
            {
                this.getEnumeratorFunc = getEnumeratorFunc;
            }

            public IEnumerator<T> GetEnumerator()
            {
                return getEnumeratorFunc();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return getEnumeratorFunc();
            }
        }
    }
}

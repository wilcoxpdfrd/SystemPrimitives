using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public class Items<T>
    {
        List<T> items = new List<T>();
        private Items(T[] items)
        {
            this.items.AddRange(items);
        }

        internal Items(T item, T[] items)
        {
            this.items.Add(item);

            this.items.AddRange(items);
        }

        public static Items<T> Create(params T[] items)
        {
            return new Items<T>(items);
        }

        public static implicit operator T[](Items<T> items)
        {
            return items.items.ToArray();
        }

        public static implicit operator Items<T>(T[] items)
        {
            return new Items<T>(items);
        }
    }

    public static class ItemsExtension
    {
        public static Items<T> ToItems<T>(this T item, params T[] items)
        {
            return new Items<T>(item, items);
        }
    }
}

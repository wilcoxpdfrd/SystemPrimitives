using System;

namespace AllVerge.SystemPrimitives.Collections
{
    internal class CompareHelpers
    {
        internal static ICollectionItemComparer<T> CreateDefaultCollectionItemComparer<T>()
        {
            Type typeOfT = typeof(T);

            if (typeof(IComparable<T>).IsAssignableFrom(typeOfT) && typeof(IEquatable<T>).IsAssignableFrom(typeOfT))
            {
                Type comparerType = typeof(DefaultCollectionItemComparer<>).MakeGenericType(typeOfT);

                return (ICollectionItemComparer<T>)Activator.CreateInstance(comparerType);
            }

            throw new NotSupportedException($"Cannot create a collection item comparer for item type '{typeOfT}': {typeOfT} does not derive from {typeof(IEquatable<T>)} and {typeof(IComparable<T>)}.");
        }

        class DefaultCollectionItemComparer<T> : ICollectionItemComparer<T> where T : IEquatable<T>, IComparable<T>
        {
            public int Compare(T x, T y)
            {
                return x.CompareTo(y);
            }

            public bool Equals(T x, T y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(T obj)
            {
                return obj.GetHashCode();
            }
        }
    }
}
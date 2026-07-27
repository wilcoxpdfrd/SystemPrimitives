using AllVerge.SystemPrimitives.Reflection;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public static class CollectionExtensions
    {
        /// <summary>
        /// Returns the string that results from concatenting the items in the <paramref name="collection"/>, 
        /// using the given <paramref name="separator"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static String ToString<T>(this IEnumerable<T> collection, String separator)
        {
            return String.Join(separator, collection.Select(i => i.ToString()).ToArray());
        }

        /// <summary>
        /// Concatenates <paramref name="item"/> with <paramref name="items"/>, all of type <typeparamref name="T"/>, 
        /// and returns an array.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public static T[] ItemizeToArray<T>(this T item, params T[] items)
        {
            return item.Itemize((IEnumerable<T>)items).ToArray();
        }

        /// <summary>
        /// Concatenates <paramref name="item"/> with <paramref name="items"/>, all of type <typeparamref name="T"/>, 
        /// and returns the resulting enumberable.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public static IEnumerable<T> Itemize<T>(this T item, params T[] items)
        {
            return item.Itemize((IEnumerable<T>)items);
        }

        /// <summary>
        /// Concatenates <paramref name="item"/> with <paramref name="items"/>, all of type <typeparamref name="T"/>, 
        /// and returns the resulting enumberable.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public static IEnumerable<T> Itemize<T>(this T item, IEnumerable<T> items)
        {
            if (items.Count() > 0)

                return Enumerable.Concat(new T[] { item }, items);

            return new T[] { item };
        }

        /// <summary>
        /// Calculates a hashcode over the <paramref name="items"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        public static int GetItemsHashCode<T>(this IEnumerable<T> items)
        {
            if (items.Count() == 0)

                return 0;

            List<int> hashCodes = new List<int>();

            foreach (T item in items)
            {
                hashCodes.Add(item.GetHashCode());
            }

            int hashCode = 17;

            foreach (int itemHash in hashCodes.OrderBy(h => h))

                hashCode = hashCode * 23 + itemHash;

            return hashCode;
        }

        /// <summary>
        /// Determines whether two sets of items are equal by comparing the elements using <paramref name="itemEqualityComparer"/> (or the default <see cref="IEqualityComparer{T}"/> for <typeparamref name="T"/>), 
        /// irrespective of the order of the items in each set.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="these"></param>
        /// <param name="items"></param>
        /// <param name="itemEqualityComparer"></param>
        /// <returns></returns>
        public static bool ItemsEqual<T>(this IEnumerable<T> these, IEnumerable<T> items, IEqualityComparer<T> itemEqualityComparer = null)
        {
            if (these == null)
                return items == null;
            if (items == null)
                return false;
            if (ReferenceEquals(these, items))
                return true;
            if (itemEqualityComparer == null)
                itemEqualityComparer = EqualityComparer<T>.Default;
            Dictionary<int, List<T>> cnt = new Dictionary<int, List<T>>();
            foreach (T leftItem in these)
            {
                int leftHashCode = itemEqualityComparer.GetHashCode(leftItem);
                if (!cnt.ContainsKey(leftHashCode))
                    cnt.Add(leftHashCode, new List<T>());
                cnt[leftHashCode].Add(leftItem);
            }
            foreach (T rightItem in items)
            {
                int rightHashCode = itemEqualityComparer.GetHashCode(rightItem);
                if (cnt.ContainsKey(rightHashCode))
                {
                    List<T> lst = cnt[rightHashCode];
                    if (lst.Count == 1)
                        lst.RemoveAt(0);
                    else
                    {
                        foreach (T item in lst)
                        {
                            if (itemEqualityComparer.Equals(rightItem, item))
                            {
                                lst.Remove(item);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            return cnt.All(i => i.Value.Count == 0);
        }

        /// <summary>
        /// Returns true if <paramref name="collection"/> contains the item
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool ContainsItem<T>(this IEnumerable<T> collection, T item) where T : IEquatable<T>
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                while (iterator.MoveNext())
                {
                    if (iterator.Current.Equals(item))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Finds the first occurrence of item in <paramref name="collection"/> that satisfies the predicate match
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public static T Find<T>(this IEnumerable<T> collection, Predicate<T> match)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (match == null)
                throw new ArgumentNullException(nameof(match));
            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                while (iterator.MoveNext())
                {
                    if (match(iterator.Current))
                    {
                        return iterator.Current;
                    }
                }
                return default(T);
            }
        }

        /// <summary>
        /// Finds all the items in <paramref name="collection"/> that satisfy the predicate match
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public static IEnumerable<T> FindAll<T>(this IEnumerable<T> collection, Predicate<T> match)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (match == null)
                throw new ArgumentNullException(nameof(match));
            foreach (T item in collection)
            {
                if (match(item))
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Finds all the items in collection1 that are not in collection2
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection1"></param>
        /// <param name="collection2"></param>
        /// <returns></returns>
        public static IEnumerable<T> FindComplement<T>(this IEnumerable<T> collection1, IEnumerable<T> collection2) where T : IEquatable<T>
        {
            foreach (T item in collection1)
            {
                if (ContainsItem(collection2, item) == false)
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Finds all the items that are not in the intersection of collection1 and collection2
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection1"></param>
        /// <param name="collection2"></param>
        /// <returns></returns>
        public static IEnumerable<T> FindComplementIntersection<T>(this IEnumerable<T> collection1, IEnumerable<T> collection2) where T : IEquatable<T>
        {
            IEnumerable<T> complement1 = FindComplement(collection1, collection2);
            IEnumerable<T> complement2 = FindComplement(collection2, collection1);
            return FindUnion(complement1, complement2);
        }

        /// <summary>
        /// Returns a collection of all the distinct items in <paramref name="collection"/> (no duplicates)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <returns></returns>
        public static IEnumerable<T> FindDistinct<T>(this IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            IList<T> list = new List<T>();
            foreach (T item in collection)
            {
                if (list.Contains(item) == false)
                {
                    list.Add(item);
                }
            }
            foreach (T item in list)
            {
                yield return item;
            }
        }

        /// <summary>
        /// Finds the union of collection1 and collection2
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection1"></param>
        /// <param name="collection2"></param>
        /// <returns></returns>
        public static IEnumerable<T> FindUnion<T>(this IEnumerable<T> collection1, IEnumerable<T> collection2) where T : IEquatable<T>
        {
            LinkedList<T> union = new LinkedList<T>(FindDistinct(collection1));

            Action<T> action =
                delegate (T t)
                {
                    if (union.Find(t) == null)
                    {
                        union.AddLast(t);
                    }
                };
            ForEach(collection2, action);
            foreach (T item in union)
            {
                yield return item;
            }
        }

        /// <summary>
        /// Find the index of the first occurrence of item in <paramref name="collection"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int FindIndex<T>(this IEnumerable<T> collection, T value) where T : IEquatable<T>
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                int index = 0;
                while (iterator.MoveNext())
                {
                    if (iterator.Current.Equals(value) == false)
                    {
                        index++;
                    }
                    else
                    {
                        return index;
                    }
                }
                return -1;
            }
        }

        /// <summary>
        /// Finds the index of the first occurrence of an item in the <paramref name="collection"/> matching <paramref name="match"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public static int FindIndex<T>(this IEnumerable<T> collection, Predicate<T> match)
        {
            if (collection == null)

                throw new ArgumentNullException(nameof(collection));

            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                int index = 0;
                while (iterator.MoveNext())
                {
                    if (!match.Invoke(iterator.Current))
                    {
                        index++;
                    }
                    else
                    {
                        return index;
                    }
                }
                return -1;
            }
        }

        /// <summary>
        /// Finds the indices of all the items in the <paramref name="collection"/> matching <paramref name="match"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        public static int[] FindIndices<T>(this IEnumerable<T> collection, Predicate<T> match)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                int index = 0;
                List<int> indices = new List<int>();
                while (iterator.MoveNext())
                {
                    if (match.Invoke(iterator.Current))
                    {
                        indices.Add(index);
                    }
                    index++;
                }
                return indices.ToArray();
            }
        }

        /// <summary>
        /// Projects each element of a sequence into a new form; <paramref name="selector"/> includes the index of each item in the <paramref name="collection"/> as an argument.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="V"></typeparam>
        /// <param name="collection"></param>
        /// <param name="selector"></param>
        /// <returns></returns>
        public static IEnumerable<V> SelectWithIndex<T, V>(this IEnumerable<T> collection, Func<T, Int32, V> selector)
        {
            int i = 0;
            return collection.Select(t => selector(t, i++));
        }

        /// <summary>
        ///  Performs the action on every item in <paramref name="collection"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="action"></param>
        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (action == null)
                throw new ArgumentNullException(nameof(action));
            using (IEnumerator<T> iterator = collection.GetEnumerator())
            {
                while (iterator.MoveNext())
                {
                    action(iterator.Current);
                }
            }
        }

        /// <summary>
        /// Maps an instance of <typeparamref name="T"/> to an <see cref="IEnumerable{T}"/>.  
        /// The <paramref name="item"/> becomes the only item in the result.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <returns></returns>
        public static IEnumerable<T> ToEnumerable<T>(this T item)
        {
            return CollectionUtils.ToEnumerable(item);
        }

        /// <summary>
        /// Maps instances of <typeparamref name="T"/> and <paramref name="items"/> to an <see cref="IEnumerable{T}"/>.  
        /// The <paramref name="item"/> becomes the first item in the result, 
        /// and the <paramref name="items"/> the remaining items in the result.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public static IEnumerable<T> ToEnumerable<T>(this T item, params T[] items)
        {
            int l = items.Length;

            if (l == 0)

                return new T[] { item };

            T[] copy = new T[l + 1];

            copy[0] = item;

            Array.Copy(items, 0, copy, 1, l);

            return copy;
        }

        /// <summary>
        /// Produces an array where each element of <paramref name="enumerable"/> is cast
        /// to a corresponding element of <paramref name="elementType"/> in the array.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="elementType"></param>
        /// <remarks>
        /// If the items in <paramref name="enumerable"/> cannot be cast to <paramref name="elementType"/>, 
        /// the array is populated with the default value of <paramref name="elementType"/>.
        /// </remarks>
        /// <returns></returns>
        public static Array ToArrayOfElementType<T>(this IEnumerable<T> enumerable, Type elementType)
        {
            T[] array = enumerable.ToArray();

            Array destinationArray = Array.CreateInstance(elementType, array.Length);

            int index = 0;

            foreach (T item in enumerable)

                destinationArray.SetValue(item.TryCast(elementType), index++);

            return destinationArray;
        }

        /// <summary>
        /// Trys to return the value at <paramref name="index"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns>true if <paramref name="index"/> produces a value.</returns>
        public static bool TryGetElementAt<T>(this IEnumerable<T> collection, int index, out T value)
        {
            if (collection == null)

                throw new ArgumentNullException(nameof(collection));

            int collectionCount = collection.Count();

            if (0 <= index && index < collectionCount)
            {
                value = collection.ElementAt(index);

                return true;
            }

            value = default(T);

            return false;
        }
    }
}

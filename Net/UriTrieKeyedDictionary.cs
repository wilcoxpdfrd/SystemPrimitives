using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Net
{
    using AllVerge.SystemPrimitives.Collections;

    public class UriTrieKeyedDictionary<TValue> : TrieKeyedDictionary<Uri, TValue>
    {
        public UriTrieKeyedDictionary() : base(u => new Uri(u))
        {
        }

        public UriTrieKeyedDictionary(IDictionary<Uri, TValue> items) : base(u => new Uri(u), items)
        {
        }

        /// <summary>
        /// Tries to get the item whose key is the longest Uri that <paramref name="searchUri"/> starts with.
        /// </summary>
        /// <param name="searchUri"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetLongestStartsWithMatchValue(String searchUri, out TValue value)
        {
            return TryGetValueForLongestStartsWithMatch(new Uri(searchUri), out value);
        }

        /// <summary>
        /// Tries to get the item whose key is the longest Uri that <paramref name="searchUri"/> starts with.
        /// </summary>
        /// <param name="searchUri"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetValueForLongestStartsWithMatch(Uri searchUri, out TValue value)
        {
            if (base.TryGetKeyValuesByPrefix(new Uri(searchUri.GetLeftPart(UriPartial.Authority)), out IEnumerable<KeyValuePair<Uri, TValue>> items))
            {
                KeyValuePair<Uri, TValue> item = items.OrderByDescending(i => i.Key.AbsoluteUri.Length).FirstOrDefault(i => searchUri.AbsoluteUri.StartsWith(i.Key.AbsoluteUri));

                if (item.Key != default(Uri))
                {
                    value = item.Value;

                    return true;
                }
            }

            value = default(TValue);

            return false;
        }
    }
}

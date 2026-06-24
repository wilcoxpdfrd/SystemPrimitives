using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public static class DictionaryExtensions
    {
        /// <summary>
        /// Adds <paramref name="value"/> in the <paramref name="map"/> with the type of <typeparamref name="TValue"/> as key.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="value"></param>
        public static void Add<TValue>(this IDictionary<Object, Object> map, TValue value) 
        {
            map.Add(typeof(TValue), value);
        }

        /// <summary>
        /// Adds <paramref name="value"/> in the <paramref name="map"/> with the type of <typeparamref name="TBaseValue"/> as key; 
        /// <typeparamref name="TValue"/> is or derives from <typeparamref name="TBaseValue"/>.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="value"></param>
        public static void Add<TBaseValue, TValue>(this IDictionary<Object, Object> map, TValue value) where TValue : TBaseValue
        {
            map.Add(typeof(TBaseValue), value);
        }

        /// <summary>
        /// Gets the value in the <paramref name="map"/> for <paramref name="key"/> if it is found; otherwise gets the default value.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <returns></returns>
        public static TValue GetValueOrDefault<TValue>(this IDictionary<Object, Object> map, String key)
        {
            if (map.TryGetValue(key, out TValue value))

                return value;

            return default(TValue);
        }

        /// <summary>
        /// Gets the value in the <paramref name="map"/> whose key is the type of value if it is found; otherwise gets the default value.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <returns></returns>
        public static TValue GetValueOrDefault<TValue>(this IDictionary<Object, Object> map)
        {
            if (map.TryGetValue(typeof(TValue), out TValue value))

                return value;

            return default(TValue);
        }

        /// <summary>
        /// Gets the value in the <paramref name="map"/> for <paramref name="key"/> if it is found; otherwise gets the default value.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static TValue GetValueOrDefault<TValue>(this IDictionary<String, Object> map, String key)
        {
            if (map.TryGetValue(key, out Object value))
            {
                if (value is TValue)
                    
                    return (TValue)value;
            }

            return default(TValue);
        }

        /// <summary>
        /// Tries to get the value in the <paramref name="map"/> for <paramref name="key"/>.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGetValue<TValue>(this IDictionary<Object, Object> map, String key, out TValue value)
        {
            return map.TryGetValue<Object, Object, TValue>(key, out value);
        }

        /// <summary>
        /// Tries to get the value in the <paramref name="map"/> whose key is the type of value.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGetValue<TValue>(this IDictionary<Object, Object> map, out TValue value)
        {
            return map.TryGetValue<Type, TValue, TValue>(typeof(TValue), out value);
        }

        /// <summary>
        /// Tries to get the value in the <paramref name="map"/> for <paramref name="key"/>.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGetValue<TValue>(this IDictionary<Object, Object> map, Type key, out TValue value)
        {
            return map.TryGetValue<Type, TValue, TValue>(key, out value);
        }

        /// <summary>
        /// Tries to get the value in the <paramref name="map"/> for <paramref name="key"/>; 
        /// <typeparamref name="TValue"/> is or derives from <typeparamref name="TBaseValue"/>.
        /// Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TBaseValue"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGetValue<TKey, TBaseValue, TValue>(this IDictionary<Object, Object> map, TKey key, out TValue value) where TValue : TBaseValue
        {
            if (map.ContainsKey(key))
            {
                value = (TValue)map[key];

                return true;
            }

            value = default(TValue);

            return false;
        }


        /// <summary>
        /// Tries to remove the value in the <paramref name="map"/> for <paramref name="key"/>.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryRemoveValue<TValue>(this IDictionary<Object, Object> map, String key, out TValue value)
        {
            return map.TryRemoveValue<Object, Object, TValue>(key, out value);
        }

        /// <summary>
        /// Tries to remove the value in the <paramref name="map"/> whose key is the type of value.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryRemoveValue<TValue>(this IDictionary<Object, Object> map, out TValue value)
        {
            return map.TryRemoveValue<Type, TValue, TValue>(typeof(TValue), out value);
        }

        /// <summary>
        /// Tries to remove the value in the <paramref name="map"/> for <paramref name="key"/>.  Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryRemoveValue<TValue>(this IDictionary<Object, Object> map, Type key, out TValue value)
        {
            return map.TryRemoveValue<Type, TValue, TValue>(key, out value);
        }

        /// <summary>
        /// Tries to remove the value in the <paramref name="map"/> for <paramref name="key"/>; 
        /// <typeparamref name="TValue"/> is or derives from <typeparamref name="TBaseValue"/>.
        /// Returns true if it is found; otherwise false.
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TBaseValue"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="map"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryRemoveValue<TKey, TBaseValue, TValue>(this IDictionary<Object, Object> map, TKey key, out TValue value) where TValue : TBaseValue
        {
            if (map.ContainsKey(key))
            {
                value = (TValue)map[key];

                return map.Remove(key);
            }

            value = default(TValue);

            return false;
        }
    }
}

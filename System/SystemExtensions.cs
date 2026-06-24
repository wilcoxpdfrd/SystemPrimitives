using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;

namespace System
{
    using Humanizer;

    public static class SystemExtensions
    {
        /// <summary>
        /// FormatString handles the case that args can themselves contain formatting instructions, which will be applied recursively.
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <remarks>
        /// For formatting reference:
        /// http://blog.stevex.net/string-formatting-in-csharp/
        /// </remarks>
        public static string FormatString(this string format, params object[] args)
        {
            if (args.Length == 0)

                return format;

            for (int i = args.Length - 1; i > -1; i--)
            {
                if (args[i] is string)
                {
                    if (new Regex(@"\{\d*\}").IsMatch(args[i].ToString(), 0))
                    {
                        string formatted = String.Format(args[i].ToString(), args.Skip(i + 1).ToArray());

                        args = args.Take(i).Union(new string[] { formatted }).ToArray();

                        return FormatString(format, args);
                    }
                }
            }

            return String.Format(format, args);
        }

        /// <summary>
        /// Removes <paramref name="value"/> from the start of the current System.String object.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="value">A string to remove, or null.</param>
        /// <returns>
        /// The string that remains after <paramref name="value"/> is removed from the start of the current string.
        /// If <paramref name="value"/> is null, white-space characters are removed instead.
        /// </returns>
        public static string TrimStart(this string input, string value)
        {
            if (input == null)

                return null;

            if (value == null)

                return input.TrimStart();

            int startIndex = input.IndexOf(value);

            if (startIndex == 0)

                return input.Substring(value.Length);

            return input;
        }

        /// <summary>
        /// Removes <paramref name="value"/> from the end of the current System.String object.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="value">A string to remove, or null.</param>
        /// <returns>
        /// The string that remains after <paramref name="value"/> is removed from the end of the current string.
        /// If <paramref name="value"/> is null, white-space characters are removed instead.
        /// </returns>
        public static string TrimEnd(this string input, string value)
        {
            if (input == null)

                return null;

            if (value == null)

                return input.TrimEnd();

            if (input.EndsWith(value))

                return input.Remove(input.LastIndexOf(value));

            return input;
        }

        /// <summary>
        /// The ToLowerCamelcase function converts the value of the parameter to camel case where the first letter is lowercase.
        /// </summary>
        /// <example>
        /// UserId --> userId
        /// </example>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ToLowerCamelcase(this string input)
        {
            // ToDo:  Add localization  (when Raml supports non-enUS localizations) - see Humanizer.Configuration
            return input.Camelize();
        }

        /// <summary>
        /// The ToUpperCamelcase function converts the value of the parameter to camel case where the first letter is uppercase.
        /// </summary>
        /// <example>
        /// userId --> UserId 
        /// </example>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ToUpperCamelcase(this string input)
        {
            // ToDo:  Add localization  (when Raml supports non-enUS localizations) - see Humanizer.Configuration
            return input.Pascalize();
        }

        /// <summary>
        /// Returns a <see cref="TimeSpan"/> that represents the time span between the given <see cref="DateTime"/> instance and now, offset by adding <paramref name="timeSpan"/>.
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static TimeSpan OffsetFromNowBy(this DateTime dateTime, TimeSpan timeSpan)
        {
            return dateTime.Subtract(DateTime.Now).Add(timeSpan);
        }

        private static Dictionary<Type, MapperConfiguration> cloneMapperMap = new Dictionary<Type, MapperConfiguration>();

        public static bool TryClone(this Object obj, out Object clone)
        {
            if (obj == null)

                throw new ArgumentNullException(nameof(obj));

            Type objectType = obj.GetType();

            if (objectType.IsPrimitive)

                clone = obj;

            else if (obj is ICloneable)

                clone = (obj as ICloneable).Clone();

            else
            {
                MapperConfiguration mapperConfiguration;

                if (!cloneMapperMap.ContainsKey(objectType))

                    cloneMapperMap.Add(objectType, new MapperConfiguration(cfg => cfg.CreateMap(objectType, objectType)));

                mapperConfiguration = cloneMapperMap[objectType];

                clone = FormatterServices.GetUninitializedObject(objectType);

                new Mapper(mapperConfiguration).Map(obj, clone);
            }

            return clone != null;
        }

        public static bool TryClone<T>(this T obj, ref T clone)
        {
            Type objectType = obj.GetType();

            if (objectType.IsPrimitive)

                clone = obj;

            else if (obj is ICloneable)

                clone = (T)(obj as ICloneable).Clone();

            else
            {
                MapperConfiguration mapperConfiguration;

                if (!cloneMapperMap.ContainsKey(objectType))

                    cloneMapperMap.Add(objectType, new MapperConfiguration(cfg => cfg.CreateMap<T, T>()));

                mapperConfiguration = cloneMapperMap[objectType];

                new Mapper(mapperConfiguration).Map(obj, clone);
            }

            return !EqualityComparer<T>.Default.Equals(clone, default(T));
        }
    }
}

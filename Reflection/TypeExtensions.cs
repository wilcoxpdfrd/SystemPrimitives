using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Globalization;
using System.ComponentModel;

namespace AllVerge.SystemPrimitives.Reflection
{
    /// <summary>
    /// Provides extension methods to <see cref="Reflection"/> namespace.
    /// </summary>
    public static class TypeExtensions
    {
        /// <summary>
        /// Gets the interfaces implemented by <paramref name="type"/>, and not those that are inherited.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static IEnumerable<Type> GetImplementedInterfaces(this Type type)
        {
            Type[] allInterfaces = type.GetInterfaces();

            return allInterfaces.Except(allInterfaces.SelectMany(t => t.GetInterfaces()));
        }

        /// <summary>
        /// Attempts to get the System.Type with the specified name, performing a case-sensitive search and specifying whether to throw an exception if the type is not found.
        /// </summary>
        /// <param name="typeName">The assembly-qualified name of the type to get. See System.Type.AssemblyQualifiedName.  If the type is in the currently executing assembly or in Mscorlib.dll, it is sufficient to supply the type name qualified by its namespace.</param>
        /// <param name="type">The type with the specified name.</param>
        /// <param name="exception">If the type is not found, this is the exception associated with that failure.</param>
        /// <returns>Boolean indicated success or failure of the attempt.</returns>
        public static bool TryGetType(string typeName, out Type type, out Exception exception)
        {
            type = null;
            exception = null;

            try
            {
                type = Type.GetType(typeName, true);
            }
            catch (Exception e)
            {
                exception = e;
            }

            return type != null;
        }

        /// <summary>
        /// Gets the <see cref="System.Reflection.MethodInfo"/> specified by the parameters.
        /// </summary>
        /// <param name="type">The type that declares or implements the method.</param>
        /// <param name="methodName">The name of the method.</param>
        /// <param name="returnType">The return type of the method.</param>
        /// <param name="bindingFlags">A bitmask comprised of one or more <see cref="System.Reflection.BindingFlags"/> that specify how the search is conducted, or Zero, to return null.</param>
        /// <returns>The <see cref="System.Reflection.MethodInfo"/>.</returns>
        public static MethodInfo GetMethod(this Type type, string methodName, Type returnType, BindingFlags bindingFlags)
        {
            MethodInfo methodInfo =
                Array.Find(
                    type.GetMethods(bindingFlags),
                        delegate(MethodInfo mi)
                        {
                            return ((mi.Name == methodName) && (returnType.IsAssignableFrom(mi.ReturnType) && mi.GetParameters().First().ParameterType == type));
                        });

            if (methodInfo == null)
                methodInfo =
                    Array.Find(
                        returnType.GetMethods(bindingFlags),
                            delegate(MethodInfo mi)
                            {
                                return ((mi.Name == methodName) && (returnType.IsAssignableFrom(mi.ReturnType) && mi.GetParameters().First().ParameterType == type));
                            });

            return methodInfo;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="object"></param>
        /// <param name="memberName"></param>
        /// <param name="bindingAttr"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static T GetValue<T>(this Object @object, string memberName, BindingFlags bindingAttr, params object[] index)
        {
            if ((bindingAttr | BindingFlags.GetField) == BindingFlags.GetField)
            
                return (T)@object.GetType().GetField(memberName, bindingAttr).GetValue(@object);
            
            else if ((bindingAttr | BindingFlags.GetProperty) == BindingFlags.GetProperty)
                
                return (T)@object.GetType().GetProperty(memberName, bindingAttr).GetValue(@object, index);

            throw new NotImplementedException("Supported bindings are GetProperty and GetField.", new ArgumentOutOfRangeException("bindingAttr"));
        }

        /// <summary>
        /// Determines whether an instance of <typeparamref name="T"/> is assignable to an instance of <paramref name="type"/>.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsAssignableTo<T>(this Type type)
        {
            return type.IsAssignableFrom(typeof(T));
        }

        /// <summary>
        /// Returns the default value for <paramref name="type"/>.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object GetDefaultValue(this Type type)
        {
            if (type.IsValueType)
            {
                return Activator.CreateInstance(type);
            }
            return null;
        }

        /// <summary>
        /// Attempts to parse <paramref name="stringValue"/> as an instance of <typeparamref name="T"/>.
        /// If the attempt fails, and <paramref name="throwOnFailure"/>, throws an exception.
        /// Otherwise, returns the default instance value of <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stringValue"></param>
        /// <param name="throwOnFailure"></param>
        /// <returns></returns>
        public static T ParseString<T>(this String stringValue, bool throwOnFailure)
        {
            try
            {
                if (stringValue.TryParseString(out T value))

                    return value;
            }
            catch (Exception e)
            {
                if (throwOnFailure)

                    throw e;
            }

            return default(T);
        }

        /// <summary>
        /// Tries to parse <paramref name="stringValue"/> as type <typeparamref name="T"/>, and assign the result to <paramref name="value"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stringValue"></param>
        /// <param name="value"></param>
        /// <exception cref="System.InvalidCastException">
        /// This conversion is not supported.
        /// </exception>
        /// <exception cref="System.OverflowException">
        /// The <paramref name="stringValue"/> represents a value that is out of the range of the conversion <see cref="Type"/>.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// The <paramref name="stringValue"/> cannot be parsed to a value of the conversion <see cref="Type"/>.
        /// /// </exception>
        /// <exception cref="System.ArgumentNullException">
        /// The <paramref name="stringValue"/> is null.
        /// </exception>
        /// <remarks>The function will return false if there is no provider that can parse <paramref name="stringValue"/> to <paramref name="value"/> (to the type <typeparamref name="T"/>), and the default value for <typeparamref name="T"/> will be assigned to <paramref name="value"/>.</remarks>
        /// <returns>true if <paramref name="value"/> was successfully assigned the result of parsing <paramref name="stringValue"/>.  Otherwise false.</returns>
        public static Boolean TryParseString<T>(this String stringValue, out T value)
        {
            Type type = typeof(T);

            Type t = Nullable.GetUnderlyingType(type);

            if (t != null)

                type = t;

            if (type.IsEnum)
            {
                value = (T)Enum.Parse(type, stringValue);

                return true;
            }
            else if (typeof(IConvertible).IsAssignableFrom(type))
            {
                value = (T)Convert.ChangeType(stringValue, type, CultureInfo.InvariantCulture);

                return true;
            }

            value = default(T);

            return false;
        }

        /// <summary>
        /// Attempts to cast <paramref name="value"/> to <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to cast to.</typeparam>
        /// <param name="value">The object to cast.</param>
        /// <param name="throwInvalidCastException">Pass true to throw an <see cref="InvalidCastException"/> if <paramref name="value"/> is not castable.  Otherwise returns default(T) if <paramref name="value"/> is not castable.</param>
        /// <returns>The <paramref name="value"/> as T or default(T).</returns>
        public static T TryCast<T>(this object value, bool throwInvalidCastException = false)
        {
            if (value == null)
            {
                if (throwInvalidCastException)
                    throw new InvalidCastException(
                        String.Format("null cannot be cast to type {0}.", typeof(T).FullName),
                        new ArgumentNullException("cast"));
                else
                    return default(T);
            }

            Object result = value.TryCast(typeof(T), throwInvalidCastException);

            if (result == null)

                return default(T);

            return (T)result;
        }

        /// <summary>
        /// Attempts to cast <paramref name="value"/> to <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to cast to.</typeparam>
        /// <param name="value">The object to cast.</param>
        /// <param name="throwInvalidCastException">
        /// Pass true to throw an <see cref="InvalidCastException"/> if <paramref name="value"/> is not castable.  
        /// Otherwise returns default(T) if <paramref name="value"/> is not castable.</param>
        /// <returns>The <paramref name="value"/> as T or default(T).</returns>
        public static Object TryCast(this object value, Type toType, bool throwInvalidCastException = false)
        {
            Type castType = value.GetType();

            if (toType.IsAssignableFrom(castType))
                return value;

            MethodInfo castMethodInfo =
                GetMethod(
                    castType,
                    "op_Explicit",
                    toType,
                    BindingFlags.Static | BindingFlags.Public);

            if (castMethodInfo == null)
                castMethodInfo =
                    GetMethod(
                        castType,
                        "op_Implicit",
                        toType,
                        BindingFlags.Static | BindingFlags.Public);

            if (castMethodInfo != null)
                return castMethodInfo.Invoke(null, new object[] { value });

            if (throwInvalidCastException)
                throw new InvalidCastException(
                    String.Format("Type {0} cannot be cast to type {1}.", castType.FullName, toType.FullName));

            return null;
        }

        /// <summary>
        /// Converts the <paramref name="value"/> object to type <typeparamref name="T"/> provided there is an available <seealso cref="TypeConverter"/> that supports the conversion.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T ChangeType<T>(object value)
        {
            return (T)ChangeType(typeof(T), value);
        }

        /// <summary>
        /// Converts the <paramref name="value"/> object to <paramref name="type"/> provided there is an available <seealso cref="TypeConverter"/> that supports the conversion.
        /// </summary>
        /// <param name="type">The target <see cref="Type"/> of the conversion.</param>
        /// <param name="value">the <see cref="Object"/> to be converted to the <paramref name="type"/>.</param>
        /// <returns></returns>
        public static object ChangeType(Type type, object value)
        {
            TypeConverter tc = TypeDescriptor.GetConverter(type);

            if (tc != null)

                return tc.ConvertFrom(value);

            throw new NotSupportedException(String.Format("No System.ComponentModel.TypeConverter found for {0}.", type.FullName));
        }

        /// <summary>
        /// Registers a <seealso cref="TypeConverter"/> for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to be converted.</typeparam>
        /// <typeparam name="TC">The <see cref="TypeConverter"/> with which to convert <paramref name="T"/>.</typeparam>
        public static void RegisterTypeConverter<T, TC>() where TC : TypeConverter
        {
            TypeDescriptor.AddAttributes(typeof(T), new TypeConverterAttribute(typeof(TC)));
        }
    }
}

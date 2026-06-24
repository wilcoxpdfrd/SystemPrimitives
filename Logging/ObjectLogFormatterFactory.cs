using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using AllVerge.SystemPrimitives.Collections;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public interface IObjectLogFormatterFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <param name="loggerName"></param>
        /// <returns></returns>
        IObjectLogFormatter GetObjectLogFormatterInstance(Object formattingObject, String loggerName);
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Type GetObjectBaseType();
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IObjectLogFormatterFactory<BaseType> : IObjectLogFormatterFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <param name="loggerName"></param>
        /// <returns></returns>
        IObjectLogFormatter<BaseType> GetTypedObjectLogFormatterInstance(BaseType formattingObject, String loggerName);
    }

    /// <summary>
    /// Class from which to derive concrete log formatter factory to produce log formatters of instances of type <typeparamref name="BaseType"/> or a derived type.
    /// </summary>
    /// <typeparam name="BaseType"></typeparam>
    public abstract class ObjectLogFormatterFactory<BaseType> : IObjectLogFormatterFactory<BaseType>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Type GetObjectBaseType()
        {
            return typeof(BaseType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <param name="loggerName"></param>
        /// <returns></returns>
        public IObjectLogFormatter GetObjectLogFormatterInstance(Object formattingObject, string loggerName)
        {
            return GetTypedObjectLogFormatterInstance((BaseType)formattingObject, loggerName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <param name="loggerName"></param>
        /// <returns></returns>
        public IObjectLogFormatter<BaseType> GetTypedObjectLogFormatterInstance(BaseType formattingObject, String loggerName)
        {
            IObjectLogFormatter<BaseType> instance = GetLogFormatterInstance<BaseType>(loggerName);

            return instance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="ObjectType"></typeparam>
        /// <returns></returns>
        protected abstract IObjectLogFormatter<BaseType> GetLogFormatterInstance<ObjectType>(String loggerName) where ObjectType : BaseType;
    }

    class FormatterCollection : TypeKeyedCollection<IObjectLogFormatterFactory> 
    {
        protected override Type GetKeyForItem(IObjectLogFormatterFactory item)
        {
            return item.GetObjectBaseType();
        }
    }

    /// <summary>
    /// Factory that gets a an instance of log formatter implementing <see cref="IObjectLogFormatter{ObjectType}"/>.
    /// </summary>
    public class ObjectLogFormatterFactory
    {
        class ObjectLogFormatter<ObjectType> : IObjectLogFormatter<ObjectType>
        {
            private string loggerName;

            public ObjectLogFormatter(string loggerName)
            {
                this.loggerName = loggerName;
            }

            public string LoggerName
            {
                get
                {
                    return this.loggerName;
                }
            }

            public LogEvent[] GetLogEvents(object formattingObject)
            {
                return GetLogEvents((ObjectType)formattingObject);
            }

            public LogEvent[] GetLogEvents(ObjectType formattingObject)
            {
                return new LogEvent[] { new LogEvent(this.loggerName, LoggerType.Info, Severity.INFO, formattingObject.ToString()) };
            }
        }

        static FormatterCollection formatters = new FormatterCollection();

        /// <summary>
        /// Returns a log formatter for <paramref name="formattingObject"/>, configured with <paramref name="loggerName"/>.
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <param name="loggerName"></param>
        /// <returns></returns>
        public static IObjectLogFormatter GetObjectLogFormatter(Object formattingObject, string loggerName) 
        {
            Type formattingObjectType = formattingObject.GetType();

            while (formattingObjectType != null)
            {
                if (formatters.Contains(formattingObjectType))

                    break;

                formattingObjectType = formattingObjectType.BaseType;
            }

            if (formattingObjectType != null)
            {
                return formatters[formattingObjectType].GetObjectLogFormatterInstance(formattingObject, loggerName);
            }

            return (IObjectLogFormatter<Object>)new ObjectLogFormatter<Object>(loggerName);
        }

        /// <summary>
        /// Registers an instance of a type implementing <see cref="IObjectLogFormatterFactory"/>, a factory to produce instances of <see cref="IObjectLogFormatter{ObjectType}"/>, a log formatter of instances of ObjectType.
        /// </summary>
        /// <typeparam name="ObjectLogFormatterFactoryType"></typeparam>
        public static void Register<ObjectLogFormatterFactoryType>(ObjectLogFormatterFactoryType objectLogFormatterFactory) where ObjectLogFormatterFactoryType : IObjectLogFormatterFactory
        {
            formatters.Add(objectLogFormatterFactory);
        }
    }
}

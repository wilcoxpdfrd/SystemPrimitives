using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using log4net.Core;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// An injectible interface on which implementations map an object to an array of <see cref="LogEvent"/>.
    /// </summary>
    public interface IObjectLogFormatter
    {
        /// <summary>
        /// Implement to prepare an <see cref="Array"/> of <see cref="LogEvent"/> reporting on <paramref name="formattingObject"/>.
        /// </summary>
        /// <param name="formattingObject">The formatting object.</param>
        /// <returns>An <see cref="Array"/> of <see cref="LogEvent"/>.</returns>
        LogEvent[] GetLogEvents(Object formattingObject);
    }

    /// <summary>
    /// An injectible interface on which implementations map an object of type <typeparamref name="ObjectType"/> or a derived type to an array of <see cref="LogEvent"/>.
    /// </summary>
    public interface IObjectLogFormatter<ObjectType> : IObjectLogFormatter
    {
        /// <summary>
        /// Implement to prepare an <see cref="Array"/> of <see cref="LogEvent"/> reporting on an instance of type <typeparamref name="ObjectType"/> or a derived type.
        /// </summary>
        /// <param name="formattingObject">The formatting object.</param>
        /// <returns>An <see cref="Array"/> of <see cref="LogEvent"/>.</returns>
        LogEvent[] GetLogEvents(ObjectType formattingObject);

        /// <summary>
        /// 
        /// </summary>
        String LoggerName { get; }
    }
}

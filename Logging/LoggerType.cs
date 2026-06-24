using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// An enumeration of logger types.
    /// </summary>
    public enum LoggerType
    {
        /// <summary>
        /// Signifies the root logger is the intended logger.
        /// </summary>
        Root,
        /// <summary>
        /// Signifies the intended logger is associated with a specific logical or class instance.
        /// </summary>
        Base,
        /// <summary>
        /// Signifies an event logger is the intended sink.
        /// </summary>
        Event,
        /// <summary>
        /// Signifies an info logger (a child of the base logger) is the intended sink.
        /// </summary>
        Info,
        /// <summary>
        /// Signifies an exception logger (a child of the base logger) is the intended sink.
        /// </summary>
        Exception,
        /// <summary>
        /// Signifies a message logger (a child of the base logger) is the intended sink.
        /// </summary>
        Message
    }
}

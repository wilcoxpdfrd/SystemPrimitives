using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// An enumeration that indicates the severity of events.
    /// </summary>
    public enum Severity
    {
        /// <summary>
        /// Trace severity.
        /// </summary>
        TRACE,
        /// <summary>
        /// Debug severity.
        /// </summary>
        DEBUG,
        /// <summary>
        /// Informational severity.
        /// </summary>
        INFO,
        /// <summary>
        /// Warning severity
        /// </summary>
        WARN,
        /// <summary>
        /// Error severity.
        /// </summary>
        ERROR,
        /// <summary>
        /// Fatal severity.
        /// </summary>
        FATAL,
    }
}

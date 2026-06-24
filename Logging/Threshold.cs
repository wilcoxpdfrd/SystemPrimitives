using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// An enumeration of the <see cref="Severity"/> thresholds used to filter which events are logged.
    /// </summary>
    public enum Threshold
    {
        /// <summary>
        /// 1. All events are logged - (lowest logging level).
        /// </summary>
        ALL,
        /// <summary>
        /// 2. Events whose <see cref="Severity"/> is equal to or higher than <see cref="Severity.TRACE"/> are logged.
        /// </summary>
        TRACE,
        /// <summary>
        /// 2. Events whose <see cref="Severity"/> is equal to or higher than <see cref="Severity.TRACE"/> are logged.
        /// </summary>
        DEBUG,
        /// <summary>
        /// 3. Events whose <see cref="Severity"/> is equal to or higher than <see cref="Severity.INFO"/> are logged.
        /// </summary>
        INFO,
        /// <summary>
        /// 4. Events whose <see cref="Severity"/> is equal to or higher than <see cref="Severity.WARN"/> are logged.
        /// </summary>
        WARN,
        /// <summary>
        /// 5. Events whose <see cref="Severity"/> is equal to or higher than <see cref="Severity.ERROR"/> are logged.
        /// </summary>
        ERROR,
        /// <summary>
        /// 6. Only events of <see cref="Severity.FATAL"/> are logged.
        /// </summary>
        FATAL,
        /// <summary>
        /// 7. No events are logged - (highest logging level).
        /// </summary>
        OFF
    }
}

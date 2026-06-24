using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using log4net.Core;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// Provides logging related extensions.
    /// </summary>
    public static class LoggingExtensions
    {
        /// <summary>
        /// Determines whether the <paramref name="severity"/> meets or exceeds the <paramref name="threshold"/>.
        /// </summary>
        /// <param name="severity"></param>
        /// <param name="threshold"></param>
        /// <returns></returns>
        internal static bool MeetsThreshold(this Severity severity, Threshold threshold)
        {
            return Level.Compare(severity.ToLevel(), threshold.ToLevel()) >= 0;
        }

        internal static Severity ToSeverity(this Level level)
        {
            if (level <= Level.Trace)
                return Severity.TRACE;
            else if (level <= Level.Debug)
                return Severity.TRACE;
            else if (level <= Level.Info)
                return Severity.INFO;
            else if (level <= Level.Warn)
                return Severity.WARN;
            else if (level <= Level.Error)
                return Severity.ERROR;
            else if (level <= Level.Fatal)
                return Severity.FATAL;
            else
                throw new ArgumentException("Unexpected level.", "level");
        }

        internal static Level ToThresholdLevel(this Threshold threshold)
        {
            switch (threshold)
            {
                case Threshold.ALL:
                    return Level.All;
                case Threshold.TRACE:
                    return Level.Trace;
                case Threshold.DEBUG:
                    return Level.Debug;
                case Threshold.INFO:
                    return Level.Info;
                case Threshold.WARN:
                    return Level.Warn;
                case Threshold.ERROR:
                    return Level.Error;
                case Threshold.FATAL:
                    return Level.Fatal;
                case Threshold.OFF:
                default:
                    return Level.Off;
            }
        }

        internal static Level ToLevel(this Severity severity)
        {
            switch (severity)
            {
                case Severity.TRACE:
                    return Level.Trace;
                case Severity.DEBUG:
                    return Level.Debug;
                case Severity.INFO:
                    return Level.Info;
                case Severity.WARN:
                    return Level.Warn;
                case Severity.ERROR:
                    return Level.Error;
                case Severity.FATAL:
                    return Level.Fatal;
                default:
                    throw new ArgumentException("Unexpected severity.", "severity");
            }
        }

        internal static Level ToLevel(this Threshold threshold)
        {
            switch (threshold)
            {
                case Threshold.OFF:
                    return Level.Off;
                case Threshold.TRACE:
                    return Level.Trace;
                case Threshold.DEBUG:
                    return Level.Debug;
                case Threshold.INFO:
                    return Level.Info;
                case Threshold.WARN:
                    return Level.Warn;
                case Threshold.ERROR:
                    return Level.Error;
                case Threshold.FATAL:
                    return Level.Fatal;
                default:
                    return Level.All;
            }
        }

        internal static LoggingEvent ToLoggingEvent(this LogEvent logEvent)
        {
            return new LoggingEvent(logEvent.LoggingEventData);
        }
    }
}

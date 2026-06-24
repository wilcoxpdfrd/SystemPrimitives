using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading;

using log4net.Core;
using log4net.Util;

namespace AllVerge.SystemPrimitives.Logging
{
    using AllVerge.SystemPrimitives.Collections;

    /// <summary>
    /// 
    /// </summary>
    public class LogEvent
    {
        public const uint NO_EVENTID = 0u;

        LoggingEventData data;

        private LogEvent()
        {
            this.data = new LoggingEventData();
            this.data.Properties = new PropertiesDictionary();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggerName"></param>
        /// <param name="loggerType"></param>
        /// <param name="severity"></param>
        /// <param name="message"></param>
        /// <param name="args"></param>
        public LogEvent(string loggerName, LoggerType loggerType, Severity severity, string message, params Object[] args) :
            this(loggerName, loggerType, severity, null, message, args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggerName"></param>
        /// <param name="loggerType"></param>
        /// <param name="severity"></param>
        /// <param name="eventId"></param>
        /// <param name="message"></param>
        /// <param name="args"></param>
        public LogEvent(string loggerName, LoggerType loggerType, Severity severity, LogEventId eventId, string message, params Object[] args) :
            this(loggerName, loggerType, severity, eventId, null, message, args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggerName"></param>
        /// <param name="loggerType"></param>
        /// <param name="severity"></param>
        /// <param name="stackTrace"></param>
        /// <param name="message"></param>
        /// <param name="args"></param>
        public LogEvent(string loggerName, LoggerType loggerType, Severity severity, StackTrace stackTrace, string message, params Object[] args) :
            this()
        {
            SetLogContext();

            SetLoggerName(loggerName, loggerType);

            this.data.Level = severity.ToLevel();

            if (stackTrace != null)
            {
                StackFrame stackFrame;

                if (stackTrace.FrameCount > 0)
                {
                    stackFrame = stackTrace.GetFrame(0);

                    MethodBase method = stackFrame.GetMethod();

                    this.data.LocationInfo = new LocationInfo(method.DeclaringType.FullName, method.Name, stackFrame.GetFileName(), stackFrame.GetFileLineNumber().ToString());

                    this.data.ExceptionString = stackTrace.ToString();
                }
                else
                    this.data.LocationInfo = new LocationInfo(typeof(Logger));
            }

            if (!String.IsNullOrEmpty(message))
            {
                if (args.Length > 0)
                    this.data.Message = String.Format(message, args);
                else
                    this.data.Message = message;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggerName"></param>
        /// <param name="loggerType"></param>
        /// <param name="severity"></param>
        /// <param name="stackTrace"></param>
        /// <param name="message"></param>
        /// <param name="args"></param>
        /// 
        public LogEvent(string loggerName, LoggerType loggerType, Severity severity, LogEventId eventId, StackTrace stackTrace, string message, params Object[] args) :
            this()
        {
            SetLogContext();

            SetLoggerName(loggerName, loggerType);

            this.data.Level = severity.ToLevel();

            this.data.Properties["IID.Type"] = "EventId";
            if (eventId.Name != null)
                this.data.Properties["IID.Name"] = eventId.Name;
            this.data.Properties["IID.Value"] = eventId.Id.ToString(CultureInfo.InvariantCulture);

            if (stackTrace != null)
            {
                StackFrame stackFrame;

                if (stackTrace.FrameCount > 0)
                {
                    stackFrame = stackTrace.GetFrame(0);

                    MethodBase method = stackFrame.GetMethod();

                    this.data.LocationInfo = new LocationInfo(method.DeclaringType.FullName, method.Name, stackFrame.GetFileName(), stackFrame.GetFileLineNumber().ToString());

                    this.data.ExceptionString = stackTrace.ToString();
                }
                else
                    this.data.LocationInfo = new LocationInfo(typeof(Logger));
            }

            if (!String.IsNullOrEmpty(message))
            {
                if (args.Length > 0)
                    this.data.Message = String.Format(message, args);
                else
                    this.data.Message = message;
            }
        }

        private void SetLogContext()
        {
            this.data.Domain = AppDomain.CurrentDomain.FriendlyName;

            IIdentity identity;

            if (Thread.CurrentPrincipal != null)
                identity = Thread.CurrentPrincipal.Identity;
            else
                identity = null;

            if (identity != null && identity.IsAuthenticated)
                this.data.Identity = identity.Name;
            else
                this.data.Identity = "anonymous";

            this.data.ThreadName = Thread.CurrentThread.Name;

            this.data.TimeStampUtc = DateTime.UtcNow;
        }

        public static String GetLoggerName(string loggerName, LoggerType loggerType)
        {
            switch (loggerType)
            {
                default:
                case LoggerType.Root:
                    return "";
                case LoggerType.Base:
                    return loggerName;
                case LoggerType.Event:
                    return string.Format("{0}.Events", loggerName);
                case LoggerType.Info:
                    return string.Format("{0}.Info", loggerName);
                case LoggerType.Exception:
                    return string.Format("{0}.Exceptions", loggerName);
                case LoggerType.Message:
                    return string.Format("{0}.Messages", loggerName);
            }
        }

        private void SetLoggerName(string loggerName, LoggerType loggerType)
        {
            this.data.LoggerName = GetLoggerName(loggerName, loggerType);
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoggerName { get { return this.data.LoggerName; } }
        /// <summary>
        /// 
        /// </summary>
        public string ThreadName { get { return data.ThreadName; } }
        /// <summary>
        /// 
        /// </summary>
        public DateTime TimeStamp { get { return data.TimeStampUtc; } }
        /// <summary>
        /// 
        /// </summary>
        public string Domain { get { return data.Domain; } }
        /// <summary>
        /// 
        /// </summary>
        public string UserName { get { return data.Identity; } }
        /// <summary>
        /// 
        /// </summary>
        public Severity Severity { get { return data.Level.ToSeverity(); } }
        /// <summary>
        /// 
        /// </summary>
        public string ClassName { get { return data.LocationInfo.ClassName; } }
        /// <summary>
        /// 
        /// </summary>
        public string FileName { get { return data.LocationInfo.FileName; } }
        /// <summary>
        /// 
        /// </summary>
        public string FullInfo { get { return data.LocationInfo.FullInfo; } }
        /// <summary>
        /// 
        /// </summary>
        public string LineNumber { get { return data.LocationInfo.LineNumber; } }
        /// <summary>
        /// 
        /// </summary>
        public string MethodName { get { return data.LocationInfo.MethodName; } }
        /// <summary>
        /// 
        /// </summary>
        public string Message { get { return data.Message; } }
        /// <summary>
        /// 
        /// </summary>
        public IDictionary<String, Object> Properties { get { return new TypedDictionary<String, Object>(data.Properties); } }

        internal LoggingEventData LoggingEventData
        {
            get { return this.data; }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;

using AllVerge.SystemPrimitives.Logging;

namespace AllVerge.SystemPrimitives.Exceptions
{
    /// <summary>
    /// 
    /// </summary>
    public class ExceptionLogFormatterFactory : ObjectLogFormatterFactory<Exception>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="ObjectType"></typeparam>
        /// <returns></returns>
        protected override IObjectLogFormatter<Exception> GetLogFormatterInstance<ObjectType>(String loggerName)
        {
            return (IObjectLogFormatter<Exception>)new ExceptionLogFormatter<ObjectType>(loggerName);
        }
    }

    /// <summary>
    /// Maps a <see cref="Exception"/> instance to an array of <see cref="LogEvent"/>.
    /// </summary>
    public class ExceptionLogFormatter<TException> : 
        IObjectLogFormatter<TException> where TException : Exception
    {
        private string loggerName;

        /// <summary>
        /// 
        /// </summary>
        public string LoggerName
        {
            get { return loggerName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ExceptionLogFormatter(String loggerName)
        {
            this.loggerName = loggerName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formattingObject"></param>
        /// <returns></returns>
        public LogEvent[] GetLogEvents(object formattingObject)
        {
            return GetLogEvents((TException)formattingObject);
        }

        /// <summary>
        /// Maps <paramref name="exception"/> to an array of <see cref="LogEvent"/>.
        /// </summary>
        /// <param name="exception"></param>
        /// 
        /// <returns></returns>
        public LogEvent[] GetLogEvents(TException exception)
        {
            List<LogEvent> logEvents = new List<LogEvent>();

            FillLogEvents(logEvents, exception);

            return logEvents.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logEvents"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        protected virtual void FillLogEvents(List<LogEvent> logEvents, TException exception)
        {
            FillExceptionLogEvents(logEvents, exception);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logEvents"></param>
        /// <param name="exception"></param>
        protected virtual void FillExceptionLogEvents(List<LogEvent> logEvents, Exception exception, bool logInnerExceptions = true)
        {
            bool isInnerException = false;

            while (exception != null)
            {
                LogEvent logEvent = GetLogEvent(exception, isInnerException);

                logEvents.Add(logEvent);

                if (exception.Data != null)
                {
                    foreach (var key in exception.Data.Keys)
                    {
                        logEvents.Add(new LogEvent(this.LoggerName, LoggerType.Exception, Severity.ERROR, "Data[{0}]={1}", key, exception.Data[key]));
                    }
                }

                if (!logInnerExceptions)

                    break;

                exception = exception.InnerException;

                isInnerException = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exception"></param>
        /// <param name="isInnerException"></param>
        /// <returns></returns>
        protected virtual LogEvent GetLogEvent(Exception exception, bool isInnerException)
        {
            StackTrace stackTrace;

            if (!isInnerException)
            {
                stackTrace = new StackTrace(exception, true);
            }
            else
            {
                stackTrace = null;
            }

            return new LogEvent(this.LoggerName, LoggerType.Exception, Severity.ERROR, stackTrace, "Exception of type {0} occured --> {1}", exception.GetType(), exception.Message);
        }
    }
}

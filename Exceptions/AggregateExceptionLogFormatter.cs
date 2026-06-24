using AllVerge.SystemPrimitives.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Exceptions
{
    /// <summary>
    /// 
    /// </summary>
    public class AggregateExceptionLogFormatterFactory : ObjectLogFormatterFactory<AggregateException>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="ObjectType"></typeparam>
        /// <returns></returns>
        protected override IObjectLogFormatter<AggregateException> GetLogFormatterInstance<ObjectType>(String loggerName)
        {
            return new AggregateExceptionLogFormatter(loggerName);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class AggregateExceptionLogFormatter : ExceptionLogFormatter<AggregateException>
    {
        /// <summary>
        /// 
        /// </summary>
        public AggregateExceptionLogFormatter(String loggerName) : base(loggerName) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logEvents"></param>
        /// <param name="exception"></param>
        protected override void FillLogEvents(List<LogEvent> logEvents, AggregateException exception)
        {
            base.FillExceptionLogEvents(logEvents, exception, false);

            foreach (Exception e in exception.InnerExceptions)
            {
                base.FillExceptionLogEvents(logEvents, e);
            }
        }
    }
}

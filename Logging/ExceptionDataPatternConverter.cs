using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

using log4net.Core;

using log4net.Layout.Pattern;

namespace AllVerge.SystemPrimitives.Logging
{
    /// <summary>
    /// <see cref="PatternLayoutConverter"/> for a <see cref="LoggingEvent.ExceptionObject"/> <see cref="Exception.Data"/> property.
    /// </summary>
    public sealed class ExceptionDataPatternConverter : PatternLayoutConverter
    {
        /// <summary>
        /// Formats <see cref="Exception.Data"/> for any <paramref name="loggingEvent"/> non-null <see cref="LoggingEvent.ExceptionObject"/>.
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="loggingEvent"></param>
        protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
        {
            if (loggingEvent.ExceptionObject != null)
            {
                var data = loggingEvent.ExceptionObject.Data;

                if (data != null)
                {
                    foreach (var key in data.Keys)
                    {
                        writer.Write("Data[{0}]={1}{2}", key, data[key], Environment.NewLine);
                    }
                }
            }
        }
    }
}

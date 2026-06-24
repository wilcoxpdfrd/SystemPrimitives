using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Resolvers;
using log4net;
using log4net.Config;
using log4net.Core;
using log4net.Repository;
using log4net.Repository.Hierarchy;
using log4net.Util;
using HierarchicalLogger = log4net.Repository.Hierarchy.Logger;

namespace AllVerge.SystemPrimitives.Logging
{
    using AllVerge.SystemPrimitives.Configuration;
    using AllVerge.SystemPrimitives.Logging.Configuration;

    /// <summary>
    /// Core Logger.
    /// </summary>
    public class Logger
    {
        public const string ROOT_LOGGER_NAME = "ROOT";

        private static readonly ILoggerRepository loggerRepository;
        private static readonly List<ConfigurationErrorsException> configurationExceptions = new List<ConfigurationErrorsException>();
        private static readonly ConcurrentDictionary<string, Logger> externalLoggers = new ConcurrentDictionary<string, Logger>();

        private ConcurrentDictionary<string, ILog> loggers = new ConcurrentDictionary<string, ILog>();

        private string baseLoggerName;

        public static IEnumerable<ConfigurationErrorsException> ConfigurationExceptions => configurationExceptions;

        static Logger()
        {
            loggerRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());

            Configure();

            // Load instance of "root" logger ... will write any configuration exceptions using root appenders ...
            GetInstance(ROOT_LOGGER_NAME);
        }

        /// <summary>
        /// Use to configure late bound logger types.
        /// </summary>
        public static void Configure()
        {
            if (ConfigManager.TryGetConfigSection("log4net", out XmlElementConfigurationSection log4netConfigSection, out Exception log4netConfigSectionException))
            {
                if (log4netConfigSection != null && log4netConfigSection.XmlElement != null)

                    XmlConfigurator.Configure(loggerRepository, log4netConfigSection.XmlElement);

                else

                    configurationExceptions.Add(new ConfigurationErrorsException("Could not find log4net configuration section found in configuration file."));
            }
            else
            {
                configurationExceptions.Add(new ConfigurationErrorsException("Could not find log4net configuration section found in configuration file.", log4netConfigSectionException));
            }

            if (ConfigManager.TryGetConfigSection("objectLogFormatters", out ObjectLogFormatterConfigurationSection objectLogFormattersConfigSection, out Exception objectLogFormattersConfigSectionException))
            {
                if (objectLogFormattersConfigSection != null)
                {
                    foreach (ObjectLogFormatterConfigurationElement objectLogFormattersConfigElement in objectLogFormattersConfigSection.ObjectLogFormatters)
                    {
                        Type objectLogFormatterFactoryType = Type.GetType(objectLogFormattersConfigElement.LogFormatterFactoryType, false);

                        if (objectLogFormatterFactoryType != null)
                        {
                            IObjectLogFormatterFactory objectLogFormatterFactory =
                                (IObjectLogFormatterFactory)Activator.CreateInstance(objectLogFormatterFactoryType);

                            ObjectLogFormatterFactory.Register(objectLogFormatterFactory);
                        }
                        else

                            configurationExceptions.Add(new ConfigurationErrorsException(String.Format("Type {0} was not found.", objectLogFormattersConfigElement.LogFormatterFactoryType), objectLogFormattersConfigElement.ElementInformation.Source, objectLogFormattersConfigElement.ElementInformation.LineNumber));
                    }
                }
            }
            else
            {
                configurationExceptions.Add(new ConfigurationErrorsException("Could not find objectLogFormatters configuration section found in configuration file.", objectLogFormattersConfigSectionException));
            }
        }

        private static bool ReadXml(string xml, out XmlElement element, out Exception exception)
        {
            XmlReader reader = null;
            element = null;
            exception = null;

            try
            {
                reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings()
                {
                    IgnoreWhitespace = true,
                    DtdProcessing = DtdProcessing.Parse,
                    XmlResolver = new XmlPreloadedResolver(),
                    ConformanceLevel = ConformanceLevel.Auto
                });

                XmlDocument responseDocument = new XmlDocument();

                responseDocument.Load(reader);

                element = responseDocument.DocumentElement;
            }
            catch (Exception e)
            {
                exception = e;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }

            return (exception == null);
        }

        private Logger(String baseLoggerName)
        {
            this.baseLoggerName = baseLoggerName;
        }

        #region Methods

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.TRACE"/>.
        /// </summary>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        /// 
        public void Trace(string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.TRACE, LogEvent.NO_EVENTID, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.DEBUG"/>.
        /// </summary>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        /// 
        public void Debug(string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.DEBUG, LogEvent.NO_EVENTID, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.INFO"/>.
        /// </summary>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        /// 
        public void Log(string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.INFO, LogEvent.NO_EVENTID, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.WARN"/>.
        /// </summary>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        /// 
        public void Warn(string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.WARN, LogEvent.NO_EVENTID, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.TRACE"/>.
        /// </summary>
        /// <param name="eventId">The Id of the event.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Trace(uint eventId, string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.TRACE, eventId, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.DEBUG"/>.
        /// </summary>
        /// <param name="eventId">The Id of the event.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Debug(uint eventId, string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.DEBUG, eventId, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.INFO"/>.
        /// </summary>
        /// <param name="eventId">The Id of the event.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Log(uint eventId, string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.INFO, eventId, message, args);
        }

        /// <summary>
        /// Logs a string message using <see cref="LoggerType.Info"/> and <see cref="Severity.WARN"/>.
        /// </summary>
        /// <param name="eventId">The Id of the event.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Warn(uint eventId, string message, params Object[] args)
        {
            this.Log(LoggerType.Info, Severity.WARN, eventId, message, args);
        }

        /// <summary>
        /// Logs a string message at the given <see cref="Severity"/> level.
        /// </summary>
        /// <param name="loggerType">The logger type to use.</param>
        /// <param name="severity">The Logging <see cref="Severity"/> level at which to log the message.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Log(LoggerType loggerType, Severity severity, string message, params Object[] args)
        {
            this.Log(loggerType, severity, LogEvent.NO_EVENTID, message, args);
        }

        /// <summary>
        /// Logs a string message at the given <see cref="Severity"/> level.
        /// </summary>
        /// <param name="loggerType">The logger type to use.</param>
        /// <param name="severity">The Logging <see cref="Severity"/> level at which to log the message.</param>
        /// <param name="eventId">The Id of the event.</param>
        /// <param name="message">The message that will be logged.</param>
        /// <param name="args">Message formatting arguments.</param>
        public void Log(LoggerType loggerType, Severity severity, LogEventId eventId, string message, params Object[] args)
        {
            Log(GetLogEvent(loggerType, severity, eventId, message, args));
        }

        /// <summary>
        /// Logs a <paramref name="formattingObject"/>.
        /// </summary>
        /// <param name="formattingObject">An object to be log formatted.</param>
        /// 
        public void Log<ObjectType>(ObjectType formattingObject)
        {
            IObjectLogFormatter formatter = 
                ObjectLogFormatterFactory.GetObjectLogFormatter(formattingObject, this.baseLoggerName);

            foreach (LogEvent logEvent in formatter.GetLogEvents(formattingObject))
            {
                Log(logEvent);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logEvent"></param>
        public void Log(LogEvent logEvent)
        {
            LoggingEvent loggingEvent = new LoggingEvent(logEvent.LoggingEventData);

            ILogger logger = GetLogger(logEvent.LoggerName);

            logger.Log(loggingEvent);
        }

        private LogEvent GetLogEvent(LoggerType loggerType, Severity severity, LogEventId eventId, string message, params Object[] args)
        {
            return new LogEvent(this.baseLoggerName, loggerType, severity, eventId, message, args);
        }

        private ILogger GetLogger(string loggerName)
        {
            if (loggerName == ROOT_LOGGER_NAME)

                return ((Hierarchy)loggerRepository).Root;

            if (!loggers.ContainsKey(loggerName))
            {
                loggers.TryAdd(loggerName, LogManager.GetLogger(loggerRepository.Name, loggerName));
            }

            return loggers[loggerName].Logger;
        }

        internal Level GetLevel(string loggerName)
        {
            return ((HierarchicalLogger)GetLogger(loggerName)).Level;
        }

        #endregion

        #region Static Methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="threshold"></param>
        public static void SetAllLoggers(Threshold threshold)
        {
            ILoggerRepository[] repositories = LogManager.GetAllRepositories();

            foreach (ILoggerRepository repository in repositories)
            {
                SetRepositoryLevel(repository, threshold);
            }

            SetRootLogger(threshold);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="threshold"></param>
        public static void SetRootLogger(Threshold threshold)
        {
            // Configure the root logger ...
            
            Hierarchy defaultHierarchy = (Hierarchy)loggerRepository;

            HierarchicalLogger rootLogger = defaultHierarchy.Root;

            rootLogger.Level = defaultHierarchy.LevelMap[threshold.ToThresholdLevel().ToString()];

            defaultHierarchy.RaiseConfigurationChanged(EventArgs.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggerName"></param>
        /// <param name="threshold"></param>
        public static void SetLogger(string loggerName, Threshold threshold)
        {
            ILoggerRepository repository = LogManager.GetRepository(loggerName);

            SetRepositoryLevel(repository, threshold);
        }

        private static void SetRepositoryLevel(ILoggerRepository repository, Threshold threshold)
        {
            //http://stackoverflow.com/questions/715941/change-log4net-logging-level-programatically

            string thresholdLevel = threshold.ToThresholdLevel().ToString();

            repository.Threshold = repository.LevelMap[thresholdLevel];

            Hierarchy hierarchy = (Hierarchy)repository;

            ILogger[] loggers = hierarchy.GetCurrentLoggers();

            foreach (ILogger logger in loggers)
            {
                ((HierarchicalLogger)logger).Level = hierarchy.LevelMap[thresholdLevel];
            }

            hierarchy.RaiseConfigurationChanged(EventArgs.Empty);
        }

        /// <summary>
        /// Gets an instance of <see cref="Logger"/> for the given <typeparamref name="LoggerType"/>.
        /// </summary>
        /// <typeparam name="LoggerType">Defines which logger instance is returned.</typeparam>
        /// <returns>An instance of <see cref="Logger"/>,</returns>
        public static Logger GetInstance<LoggerType>()
        {
            string loggerName = typeof(LoggerType).FullName;

            return GetInstance(loggerName);
        }

        /// <summary>
        /// Gets an instance of <see cref="Logger"/> for the given <paramref name="loggerType"/>.
        /// </summary>
        /// <param name="loggerType">Defines which logger instance is returned.</param>
        /// <returns>An instance of <see cref="Logger"/>,</returns>
        public static Logger GetInstance(Type loggerType)
        {
            string loggerName = loggerType.FullName;

            return GetInstance(loggerName);
        }

        /// <summary>
        /// Gets an instance of <see cref="Logger"/> for the given <paramref name="loggerName"/>.
        /// </summary>
        /// <param name="loggerName">Defines which logger instance is returned.</param>
        /// <returns>An instance of <see cref="Logger"/>,</returns>
        public static Logger GetInstance(string loggerName)
        {
            if (!externalLoggers.ContainsKey(loggerName))
            {
                externalLoggers.TryAdd(loggerName, new Logger(loggerName));

                // Write the startup config errors to loggerName log ...
                // if logging configuration faulted, there may be no appenders for loggerName, 
                // and therefore no ConfigurationErrorsException logged for this loggerName.
                // However, the Root logger will always have logged these exceptions ...

                foreach (ConfigurationErrorsException configurationException in Logger.ConfigurationExceptions)

                    externalLoggers[loggerName].Log(LoggerType.Exception, Severity.WARN, configurationException.BareMessage);
            }

            return externalLoggers[loggerName];
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        public static void Debug(Type source, string message)
        {
            LogLog.Debug(source, message);
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public static void Debug(Type source, string message, Exception exception)
        {
            LogLog.Debug(source, message, exception);
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        public static void Error(Type source, string message)
        {
            LogLog.Error(source, message);
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public static void Error(Type source, string message, Exception exception)
        {
            LogLog.Error(source, message, exception);
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        public static void Warn(Type source, string message)
        {
            LogLog.Warn(source, message);
        }

        /// <summary>
        /// Utility method that provides basic logging functionality without dependency on log bootstrapping.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public static void Warn(Type source, string message, Exception exception)
        {
            LogLog.Warn(source, message, exception);
        }

        #endregion
    }
}

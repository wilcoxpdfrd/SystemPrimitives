using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Logging.Configuration
{
    // Todo:  Complete xml comments ...
    /// <summary>
    /// 
    /// </summary>
    public class ObjectLogFormatterConfigurationElement : ConfigurationElement
    {
        /// <summary>
        /// 
        /// </summary>
        public ObjectLogFormatterConfigurationElement() {}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logFormatterFactoryType"></param>
        public ObjectLogFormatterConfigurationElement(string logFormatterFactoryType)
        {
            LogFormatterFactoryType = logFormatterFactoryType;
        }

        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("logFormatterFactoryType", Options = ConfigurationPropertyOptions.IsRequired, IsKey = true)]
        public String LogFormatterFactoryType
        {
            get
            {
                return (String)base["logFormatterFactoryType"];
            }
            set
            {
                base["logFormatterFactoryType"] = value;
            }
        }
    }
}

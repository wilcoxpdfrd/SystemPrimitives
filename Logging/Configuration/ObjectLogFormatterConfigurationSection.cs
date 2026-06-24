using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Logging.Configuration
{
    // Todo:  Complete xml comments ...
    /// <summary>
    /// 
    /// </summary>
    public class ObjectLogFormatterConfigurationSection : ConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        [ConfigurationProperty("formatters", Options = ConfigurationPropertyOptions.None)]
        [ConfigurationCollection(typeof(ObjectLogFormatterConfigurationCollection),
        AddItemName = "add",
        ClearItemsName = "clear",
        RemoveItemName = "remove")]
        public ObjectLogFormatterConfigurationCollection ObjectLogFormatters
        {
            get
            {
                return (ObjectLogFormatterConfigurationCollection)base["formatters"];
            }

            set
            {
                base["formatters"] = value;
            }
        }
    }
}

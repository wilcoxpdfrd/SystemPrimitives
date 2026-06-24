using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AllVerge.SystemPrimitives.Configuration
{
    /// <summary>
    /// Allows loading a section from a config file and retrieving the corresponding XmlElement
    /// </summary>
    public class XmlElementConfigurationSection : ConfigurationSection
    {
        XmlDocument xmlDocument;

        public XmlElement XmlElement { get => xmlDocument.DocumentElement; }

        protected override void DeserializeSection(XmlReader reader)
        {
            xmlDocument = new XmlDocument();

            xmlDocument.Load(reader);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AllVerge.SystemPrimitives.Reflection
{
    /// <summary>
    /// Provides helper methods to retrieve assembly embedded resources.
    /// </summary>
    public static class EmbeddedResourceHelper
    {
        /// <summary>
        /// Gets the document element of the xml resource embedded in <paramref name="assembly" /> at <paramref name="embeddedXmlPath" />.
        /// </summary>
        /// <param name="assembly">The assembly containing the embedded xml.</param>
        /// <param name="embeddedXmlPath">The path to the embedded Xml.</param>
        /// <returns></returns>
        public static XmlElement GetEmbeddedXml(this Assembly assembly, string embeddedXmlPath)
        {
            Stream embeddedXmlStream = assembly.GetEmbeddedStream(embeddedXmlPath);
            XmlElement result;
            if (embeddedXmlStream != null)
            {
                XmlDocument embeddedXmlDocument = new XmlDocument();
                embeddedXmlDocument.Load(embeddedXmlStream);
                result = embeddedXmlDocument.DocumentElement;
            }
            else
            {
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Gets the stream of the resource embedded in <paramref name="assembly" /> at <paramref name="embeddedResourcePath" />.
        /// </summary>
        /// <param name="assembly">The assembly containing the embedded xml.</param>
        /// <param name="embeddedResourcePath">The path to the embedded resource.</param>
        /// <returns></returns>
        public static Stream GetEmbeddedStream(this Assembly assembly, string embeddedResourcePath)
        {
            Stream result;
            if (!string.IsNullOrEmpty(embeddedResourcePath))
            {
                result = assembly.GetManifestResourceStream(embeddedResourcePath);
            }
            else
            {
                result = null;
            }
            return result;
        }
    }
}

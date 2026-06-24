using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace System.Xml
{
    using AllVerge.SystemPrimitives.Collections;
    using AllVerge.SystemPrimitives.Reflection;

    public static class SystemXmlExtensions
    {
        /// <summary>
        /// Tries to get the attribute with <paramref name="localName"/> and <paramref name="namespaceUri"/>.
        /// </summary>
        /// <param name="xmlAttributes"></param>
        /// <param name="localName"></param>
        /// <param name="namespaceUri"></param>
        /// <param name="xmlAttribute"></param>
        /// <returns></returns>
        public static bool TryGetAttribute(this XmlAttribute[] xmlAttributes, String localName, String namespaceUri, out XmlAttribute xmlAttribute)
        {
            if (xmlAttributes == null)

                xmlAttribute = null;

            else

                xmlAttribute = xmlAttributes.FirstOrDefault(a => a.LocalName == localName && a.NamespaceURI == namespaceUri);

            return xmlAttribute != null;
        }

        /// <summary>
        /// Tries to get the attribute with <paramref name="localName"/> and <paramref name="namespaceUri"/>.
        /// </summary>
        /// <param name="xmlAttributes"></param>
        /// <param name="localName"></param>
        /// <param name="namespaceUri"></param>
        /// <param name="xmlAttribute"></param>
        /// <returns></returns>
        public static bool TryGetAttribute(this XmlAttributeCollection xmlAttributes, String localName, String namespaceUri, out XmlAttribute xmlAttribute)
        {
            if (xmlAttributes == null)

                xmlAttribute = null;

            else

                xmlAttribute = xmlAttributes.OfType<XmlAttribute>().FirstOrDefault(a => a.LocalName == localName && a.NamespaceURI == namespaceUri);

            return xmlAttribute != null;
        }

        /// <summary>
        /// Gets the value of the attribute identified by <paramref name="localName"/> and <paramref name="namespaceUri"/> from <paramref name="xmlAttributes"/>.  See remarks.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="localName"></param>
        /// <param name="namespaceUri"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        /// <remarks>
        /// If the attribute exists, and it's value was successfully parsed to <paramref name="value"/>, true is returned.
        /// Otherwise, false is returned, with <paramref name="value"/> set to <paramref name="defaultValue"/>.
        /// </remarks>
        public static bool TryGetAttributeValue<T>(this XmlAttribute[] xmlAttributes, String localName, String namespaceUri, out T value, T defaultValue = default(T))
        {
            if (xmlAttributes != null)
            {
                if (xmlAttributes.TryGetAttribute(localName, namespaceUri, out XmlAttribute attribute))
                {
                    if (attribute.Value.TryParseString<T>(out value))

                        return true;
                }
            }

            value = defaultValue;

            return false;
        }

        /// <summary>
        /// Adds <paramref name="attribute"/> to <paramref name="xmlAttributes"/>, 
        /// unless there is already such an attribute with the same name and namespaceUri, 
        /// in which case the the attribute replaces the existing attribute.
        /// </summary>
        /// <param name="xmlAttributes"></param>
        /// <param name="attribute"></param>
        public static XmlAttribute[] PutAttribute(this XmlAttribute[] xmlAttributes, XmlAttribute attribute)
        {
            if (xmlAttributes == null)

                xmlAttributes = new XmlAttribute[] { attribute };

            else
            {
                int index = xmlAttributes.FindIndex(a => a.LocalName == attribute.LocalName && a.NamespaceURI == attribute.NamespaceURI);

                if (index < 0)

                    return xmlAttributes.AddAttribute(attribute, out int addedIndex);

                xmlAttributes[index] = attribute;
            }

            return xmlAttributes;
        }

        public static bool HasAttributeValue(this XmlAttribute[] xmlAttributes, String localName, String namespaceUri, String value)
        {
            XmlAttribute xmlAttribute;

            if (xmlAttributes == null)

                xmlAttribute = null;

            else

                xmlAttribute = xmlAttributes.FirstOrDefault(a => a.LocalName == localName && a.NamespaceURI == namespaceUri);

            if (xmlAttribute == null)

                return false;

            return xmlAttribute.Value == value;
        }

        public static XmlAttribute[] RemoveAttribute(this XmlAttribute[] xmlAttributes, XmlAttribute xmlAttribute, out int removedIndex)
        {
            XmlAttribute[] returnAttributes;

            if (xmlAttributes == null)
            {
                removedIndex = -1;

                returnAttributes = null;
            }
            else
            {
                removedIndex = xmlAttributes.FindIndex(a => a == xmlAttribute);

                if (removedIndex < 0)

                    returnAttributes = xmlAttributes;

                else
                {
                    int length = xmlAttributes.Length;

                    if (length == 1)

                        returnAttributes = null;

                    else
                    {
                        returnAttributes = new XmlAttribute[length - 1];

                        Array.Copy(xmlAttributes, 0, returnAttributes, 0, removedIndex);

                        Array.Copy(xmlAttributes, removedIndex + 1, returnAttributes, removedIndex, length - removedIndex - 1);
                    }
                }
            }

            return returnAttributes;
        }

        /// <summary>
        /// Adds <paramref name="xmlAttribute"/> to <paramref name="xmlAttributes"/>, 
        /// and returns the expanded array, and the index of the added attribute.
        /// </summary>
        /// <param name="xmlAttributes"></param>
        /// <param name="xmlAttribute"></param>
        /// <param name="addedIndex"></param>
        /// <returns></returns>
        public static XmlAttribute[] AddAttribute(this XmlAttribute[] xmlAttributes, XmlAttribute xmlAttribute, out int addedIndex)
        {
            XmlAttribute[] returnAttributes;

            if (xmlAttributes == null)
            {
                returnAttributes = new[] { xmlAttribute };

                addedIndex = 0;
            }
            else
            {
                int length = xmlAttributes.Length;

                returnAttributes = new XmlAttribute[length + 1];

                Array.Copy(xmlAttributes, returnAttributes, length);

                returnAttributes[length] = xmlAttribute;

                addedIndex = length + 1;
            }

            return returnAttributes;
        }

        public static XmlAttribute CreateValueAttribute(this XmlDocument xmlDocument, String qualifiedName, String namespaceUri, String value)
        {
            XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(qualifiedName, namespaceUri);

            xmlAttribute.InnerText = value;

            return xmlAttribute;
        }

        public static XmlAttribute CreateValueAttribute<T>(this XmlDocument xmlDocument, String qualifiedName, String namespaceUri, T value)
        {
            return xmlDocument.CreateValueAttribute(qualifiedName, namespaceUri, value.ToString());
        }

        public static XmlAttribute[] CloneAttributes(this XmlAttribute[] attributes, XmlDocument document)
        {
            if (attributes == null)

                return null;

            return attributes.Select(a => a.CloneAttribute(document)).ToArray();
        }

        public static XmlAttribute CloneAttribute(this XmlAttribute attribute, XmlDocument document)
        {
            if (attribute == null)

                return null;

            XmlAttribute clone = document.CreateAttribute(attribute.Prefix, attribute.LocalName, attribute.NamespaceURI);

            if (attribute.InnerXml != null)

                clone.InnerXml = attribute.InnerXml;

            else if (clone.InnerText != null)

                clone.InnerText = attribute.InnerText;

            else

                clone.Value = attribute.Value;

            return clone;
        }

        public static XmlNode[] CloneNodes(this XmlNode[] nodes, XmlDocument document)
        {
            if (nodes == null)

                return null;

            return nodes.Select(n => n.CloneNode(document)).ToArray();
        }

        public static XmlNode CloneNode(this XmlNode node, XmlDocument document)
        {
            if (node == null)

                return null;

            XmlNode clone = document.CreateNode(node.Prefix, node.LocalName, node.NamespaceURI);

            if (node.InnerXml != null)

                clone.InnerXml = node.InnerXml;

            else if (node.InnerText != null)

                clone.InnerText = node.InnerText;

            else

                clone.Value = node.Value;

            return clone;
        }
    }
}

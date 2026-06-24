using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace System.Xml.Serialization
{
    public class XmlChoiceIdentifierAttributeProvider : ICustomAttributeProvider
    {
        public object[] GetCustomAttributes(bool inherit)
        {
            return new Object[] { new XmlChoiceIdentifierAttribute() };
        }

        public object[] GetCustomAttributes(Type attributeType, bool inherit)
        {
            throw new NotImplementedException();
        }

        public bool IsDefined(Type attributeType, bool inherit)
        {
            throw new NotImplementedException();
        }

        public static XmlAttributes CreateXmlAttributes()
        {
            return new XmlAttributes(new XmlChoiceIdentifierAttributeProvider());
        }

        public static XmlAttributes CreateXmlAttributes(String choiceIdentifierMemberName)
        {
            XmlAttributes attributes = new XmlAttributes(new XmlChoiceIdentifierAttributeProvider());

            attributes.XmlChoiceIdentifier.MemberName = choiceIdentifierMemberName;

            return attributes;
        }
    }

    public static class SystemXmlSerializationExtensions
    {
        public static XmlAttributes Merge(this XmlAttributes attributes, XmlAttributes other)
        {
            if (attributes == null)

                return null;

            if (other.XmlAnyAttribute.TryClone(out XmlAnyAttributeAttribute xmlAnyAttribute))

                attributes.XmlAnyAttribute = xmlAnyAttribute;

            if (other.XmlAnyElements.TryClone(out IEnumerable<XmlAnyElementAttribute> xmlAnyElementAttributes))

                xmlAnyElementAttributes.Aggregate(attributes.XmlAnyElements, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (other.XmlArray.TryClone(out XmlArrayAttribute xmlArrayAttribute))

                attributes.XmlArray = xmlArrayAttribute;

            if (other.XmlArrayItems.TryClone(out IEnumerable<XmlArrayItemAttribute> cloneXmlArrayItemAttributes))

                cloneXmlArrayItemAttributes.Aggregate(attributes.XmlArrayItems, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (other.XmlAttribute.TryClone(out XmlAttributeAttribute xmlAttribute))

                attributes.XmlAttribute = xmlAttribute;

            if (other.XmlChoiceIdentifier.TryClone(out XmlChoiceIdentifierAttribute cloneXmlChoiceIdentifierAttribute))

                attributes.XmlChoiceIdentifier.MemberName = cloneXmlChoiceIdentifierAttribute.MemberName;

            if (other.XmlDefaultValue != null && attributes.XmlDefaultValue.TryClone(out Object cloneXmlDefaultValue))

                attributes.XmlDefaultValue = cloneXmlDefaultValue;

            if (other.XmlElements.TryClone(out IEnumerable<XmlElementAttribute> cloneXmlElementAttributes))

                cloneXmlElementAttributes.Aggregate(attributes.XmlElements, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (other.XmlEnum.TryClone(out XmlEnumAttribute cloneXmlEnumAttribute))

                attributes.XmlEnum = cloneXmlEnumAttribute;

            if (other.XmlIgnore)

                attributes.XmlIgnore = true;

            if (other.Xmlns)

                attributes.Xmlns = true;

            if (other.XmlRoot.TryClone(out XmlRootAttribute cloneXmlRootAttribute))

                attributes.XmlRoot = cloneXmlRootAttribute;

            if (other.XmlText.TryClone(out XmlTextAttribute cloneXmlTextAttribute))

                attributes.XmlText = cloneXmlTextAttribute;

            if (other.XmlType.TryClone(out XmlTypeAttribute cloneXmlTypeAttribute))

                attributes.XmlType = cloneXmlTypeAttribute;

            return attributes;
        }

        public static XmlAttributes Clone(this XmlAttributes attributes)
        {
            if (attributes == null)

                return null;

            XmlAttributes clone;

            if (attributes.XmlChoiceIdentifier == null)

                clone = new XmlAttributes();

            else

                clone = XmlChoiceIdentifierAttributeProvider.CreateXmlAttributes();

            if (attributes.XmlAnyAttribute.TryClone(out XmlAnyAttributeAttribute xmlAnyAttribute))

                clone.XmlAnyAttribute = xmlAnyAttribute;

            if (attributes.XmlAnyElements.TryClone(out IEnumerable<XmlAnyElementAttribute> xmlAnyElementAttributes))

                xmlAnyElementAttributes.Aggregate(clone.XmlAnyElements, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (attributes.XmlArray.TryClone(out XmlArrayAttribute xmlArrayAttribute))

                clone.XmlArray = xmlArrayAttribute;

            if (attributes.XmlArrayItems.TryClone(out IEnumerable<XmlArrayItemAttribute> cloneXmlArrayItemAttributes))

                cloneXmlArrayItemAttributes.Aggregate(clone.XmlArrayItems, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (attributes.XmlAttribute.TryClone(out XmlAttributeAttribute xmlAttribute))

                clone.XmlAttribute = xmlAttribute;

            if (attributes.XmlChoiceIdentifier.TryClone(out XmlChoiceIdentifierAttribute cloneXmlChoiceIdentifierAttribute))

                clone.XmlChoiceIdentifier.MemberName = cloneXmlChoiceIdentifierAttribute.MemberName;

            if (attributes.XmlDefaultValue != null && attributes.XmlDefaultValue.TryClone(out Object cloneXmlDefaultValue))

                clone.XmlDefaultValue = cloneXmlDefaultValue;

            if (attributes.XmlElements.TryClone(out IEnumerable<XmlElementAttribute> cloneXmlElementAttributes))

                cloneXmlElementAttributes.Aggregate(clone.XmlElements, (a, e) =>
                {
                    if (!a.Contains(e))

                        a.Add(e);

                    return a;
                });

            if (attributes.XmlEnum.TryClone(out XmlEnumAttribute cloneXmlEnumAttribute))

                clone.XmlEnum = cloneXmlEnumAttribute;

            if (attributes.XmlIgnore)

                clone.XmlIgnore = true;

            if (attributes.Xmlns)

                clone.Xmlns = true;

            if (attributes.XmlRoot.TryClone(out XmlRootAttribute cloneXmlRootAttribute))

                clone.XmlRoot = cloneXmlRootAttribute;

            if (attributes.XmlText.TryClone(out XmlTextAttribute cloneXmlTextAttribute))

                clone.XmlText = cloneXmlTextAttribute;

            if (attributes.XmlType.TryClone(out XmlTypeAttribute cloneXmlTypeAttribute))

                clone.XmlType = cloneXmlTypeAttribute;

            return clone;
        }

        public static bool TryClone(this XmlAnyAttributeAttribute xmlAnyAttribute, out XmlAnyAttributeAttribute cloneXmlAnyAttribute)
        {
            if (xmlAnyAttribute == null)
            {
                cloneXmlAnyAttribute = null;
            }
            else
            {
                cloneXmlAnyAttribute = new XmlAnyAttributeAttribute();
            }

            return cloneXmlAnyAttribute != null;
        }

        public static bool TryClone(this XmlAnyElementAttributes xmlAnyElementAttributes, out IEnumerable<XmlAnyElementAttribute> cloneXmlAnyElementAttributes)
        {
            if (xmlAnyElementAttributes == null || xmlAnyElementAttributes.Count == 0)

                cloneXmlAnyElementAttributes = null;

            else

                cloneXmlAnyElementAttributes = xmlAnyElementAttributes.OfType<XmlAnyElementAttribute>().Aggregate(
                    new List<XmlAnyElementAttribute>(), (l, a) => { l.Add(a.Clone()); return l; });

            return cloneXmlAnyElementAttributes != null;
        }

        private static XmlAnyElementAttribute Clone(this XmlAnyElementAttribute xmlAnyElementAttribute)
        {
            XmlAnyElementAttribute cloneXmlAnyElementAttribute = new XmlAnyElementAttribute();

            cloneXmlAnyElementAttribute.Name = xmlAnyElementAttribute.Name;
            cloneXmlAnyElementAttribute.Namespace = xmlAnyElementAttribute.Namespace;
            if (xmlAnyElementAttribute.Order >= 0)

                cloneXmlAnyElementAttribute.Order = xmlAnyElementAttribute.Order;

            return cloneXmlAnyElementAttribute;
        }

        public static bool TryClone(this XmlArrayAttribute xmlArrayAttribute, out XmlArrayAttribute cloneXmlArrayAttribute)
        {
            if (xmlArrayAttribute == null)

                cloneXmlArrayAttribute = null;

            else
            {
                cloneXmlArrayAttribute = new XmlArrayAttribute();

                cloneXmlArrayAttribute.ElementName = xmlArrayAttribute.ElementName;
                cloneXmlArrayAttribute.Form = xmlArrayAttribute.Form;
                cloneXmlArrayAttribute.IsNullable = xmlArrayAttribute.IsNullable;
                cloneXmlArrayAttribute.Namespace = xmlArrayAttribute.Namespace;
                if (xmlArrayAttribute.Order >= 0)
                    cloneXmlArrayAttribute.Order = xmlArrayAttribute.Order;
            }

            return cloneXmlArrayAttribute != null;
        }

        public static bool TryClone(this XmlArrayItemAttributes xmlArrayItemAttributes, out IEnumerable<XmlArrayItemAttribute> cloneXmlArrayItemAttributes)
        {
            if (xmlArrayItemAttributes == null || xmlArrayItemAttributes.Count == 0)

                cloneXmlArrayItemAttributes = null;

            else

                cloneXmlArrayItemAttributes = xmlArrayItemAttributes.OfType<XmlArrayItemAttribute>().Aggregate(
                    new List<XmlArrayItemAttribute>(), (l, a) => { l.Add(a.Clone()); return l; });

            return cloneXmlArrayItemAttributes != null;
        }

        private static XmlArrayItemAttribute Clone(this XmlArrayItemAttribute xmlArrayItemAttribute)
        {
            XmlArrayItemAttribute cloneXmlArrayItemAttribute = new XmlArrayItemAttribute();

            cloneXmlArrayItemAttribute.DataType = xmlArrayItemAttribute.DataType;
            cloneXmlArrayItemAttribute.ElementName = xmlArrayItemAttribute.ElementName;
            cloneXmlArrayItemAttribute.Form = xmlArrayItemAttribute.Form;
            cloneXmlArrayItemAttribute.IsNullable = xmlArrayItemAttribute.IsNullable;
            cloneXmlArrayItemAttribute.Namespace = xmlArrayItemAttribute.Namespace;
            cloneXmlArrayItemAttribute.NestingLevel = xmlArrayItemAttribute.NestingLevel;
            cloneXmlArrayItemAttribute.Type = xmlArrayItemAttribute.Type;

            return cloneXmlArrayItemAttribute;
        }

        public static bool TryClone(this XmlAttributeAttribute xmlAttribute, out XmlAttributeAttribute cloneXmlAttribute)
        {
            if (xmlAttribute == null)

                cloneXmlAttribute = null;

            else
            {
                cloneXmlAttribute = new XmlAttributeAttribute();

                cloneXmlAttribute.AttributeName = xmlAttribute.AttributeName;
                cloneXmlAttribute.DataType = xmlAttribute.DataType;
                cloneXmlAttribute.Form = xmlAttribute.Form;
                cloneXmlAttribute.Namespace = xmlAttribute.Namespace;
                cloneXmlAttribute.Type = xmlAttribute.Type;
            }

            return cloneXmlAttribute != null;
        }

        public static bool TryClone(this XmlChoiceIdentifierAttribute xmlChoiceIdentifierAttribute, out XmlChoiceIdentifierAttribute cloneXmlChoiceIdentifierAttribute)
        {
            if (xmlChoiceIdentifierAttribute == null)

                cloneXmlChoiceIdentifierAttribute = null;

            else
            {
                cloneXmlChoiceIdentifierAttribute = new XmlChoiceIdentifierAttribute();

                cloneXmlChoiceIdentifierAttribute.MemberName = xmlChoiceIdentifierAttribute.MemberName;
            }

            return cloneXmlChoiceIdentifierAttribute != null;
        }

        public static bool TryClone(this XmlElementAttributes xmlElementAttributes, out IEnumerable<XmlElementAttribute> cloneXmlElementAttributes)
        {
            if (xmlElementAttributes == null || xmlElementAttributes.Count == 0)

                cloneXmlElementAttributes = null;

            else
            {
                cloneXmlElementAttributes = xmlElementAttributes.OfType<XmlElementAttribute>().Aggregate(
                    new List<XmlElementAttribute>(), (l, a) => { l.Add(a.Clone()); return l; });
            }

            return cloneXmlElementAttributes != null;
        }

        private static XmlElementAttribute Clone(this XmlElementAttribute xmlElementAttribute)
        {
            XmlElementAttribute cloneXmlElementAttribute = new XmlElementAttribute();

            cloneXmlElementAttribute.DataType = xmlElementAttribute.DataType;
            cloneXmlElementAttribute.ElementName = xmlElementAttribute.ElementName;
            cloneXmlElementAttribute.Form = xmlElementAttribute.Form;
            cloneXmlElementAttribute.IsNullable = xmlElementAttribute.IsNullable;
            cloneXmlElementAttribute.Namespace = xmlElementAttribute.Namespace;
            if (xmlElementAttribute.Order >= 0)
                cloneXmlElementAttribute.Order = xmlElementAttribute.Order;
            cloneXmlElementAttribute.Type = xmlElementAttribute.Type;

            return cloneXmlElementAttribute;
        }

        public static bool TryClone(this XmlEnumAttribute xmlEnumAttribute, out XmlEnumAttribute cloneXmlEnumAttribute)
        {
            if (xmlEnumAttribute == null)

                cloneXmlEnumAttribute = null;

            else
            {
                cloneXmlEnumAttribute = new XmlEnumAttribute();

                cloneXmlEnumAttribute.Name = xmlEnumAttribute.Name;
            }

            return cloneXmlEnumAttribute != null;
        }

        public static bool TryClone(this XmlRootAttribute xmlRootAttribute, out XmlRootAttribute cloneXmlRootAttribute)
        {
            if (xmlRootAttribute == null)

                cloneXmlRootAttribute = null;

            else
            {
                cloneXmlRootAttribute = new XmlRootAttribute();

                cloneXmlRootAttribute.DataType = xmlRootAttribute.DataType;
                cloneXmlRootAttribute.ElementName = xmlRootAttribute.ElementName;
                cloneXmlRootAttribute.IsNullable = xmlRootAttribute.IsNullable;
                cloneXmlRootAttribute.Namespace = xmlRootAttribute.Namespace;
            }

            return cloneXmlRootAttribute != null;
        }

        public static bool TryClone(this XmlTextAttribute xmlTextAttribute, out XmlTextAttribute cloneXmlTextAttribute)
        {
            if (xmlTextAttribute == null)

                cloneXmlTextAttribute = null;

            else
            {
                cloneXmlTextAttribute = new XmlTextAttribute();

                cloneXmlTextAttribute.DataType = xmlTextAttribute.DataType;
                cloneXmlTextAttribute.Type = xmlTextAttribute.Type;
            }

            return cloneXmlTextAttribute != null;
        }

        public static bool TryClone(this XmlTypeAttribute xmlTypeAttribute, out XmlTypeAttribute cloneXmlTypeAttribute)
        {
            if (xmlTypeAttribute == null)

                cloneXmlTypeAttribute = null;

            else
            {
                cloneXmlTypeAttribute = new XmlTypeAttribute();

                cloneXmlTypeAttribute.AnonymousType = xmlTypeAttribute.AnonymousType;
                cloneXmlTypeAttribute.IncludeInSchema = xmlTypeAttribute.IncludeInSchema;
                cloneXmlTypeAttribute.Namespace = xmlTypeAttribute.Namespace;
                cloneXmlTypeAttribute.TypeName = xmlTypeAttribute.TypeName;
            }

            return cloneXmlTypeAttribute != null;
        }

        public static bool TryGetXmlRootAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type type, out XmlRootAttribute xmlRootAttribute)
        {
            if (xmlAttributeOverrides != null)
            {
                XmlAttributes xmlAttributes = xmlAttributeOverrides[type];

                if (xmlAttributes != null && xmlAttributes.XmlRoot != null)

                    xmlRootAttribute = xmlAttributes.XmlRoot;

                else

                    xmlRootAttribute = null;
            }
            else

                xmlRootAttribute = null;

            return xmlRootAttribute != null;
        }

        /// <summary>
        /// Tries to add <paramref name="itemType"/> as <paramref name="itemElementName"/> to the Items collection rooted by <paramref name="itemsType"/>.
        /// Returns true if successful, or false if this has already been done.
        /// </summary>
        /// <param name="xmlAttributeOverrides"></param>
        /// <param name="itemsType"></param>
        /// <param name="itemType"></param>
        /// <param name="itemElementName"></param>
        /// <returns></returns>
        public static bool TryAddItemsXmlElementAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type itemsType, String itemsElementName, Type itemType, String itemElementName)
        {
            string ns;

            if (itemType.TryGetXmlRootAttribute(out XmlRootAttribute rootAttribute))

                ns = rootAttribute.Namespace;

            else

                ns = null;

            XmlAttributes attrs = xmlAttributeOverrides[itemsType, itemsElementName];

            if (attrs == null)
            {
                //attrs = new XmlAttributes(itemsType.GetProperty(itemsElementName));
                attrs = new XmlAttributes();

                xmlAttributeOverrides.Add(itemsType, itemsElementName, attrs);
            }

            XmlElementAttribute itemAttribute = new XmlElementAttribute(itemElementName, itemType) { Namespace = ns };

            if (!attrs.XmlElements.Contains(itemAttribute)) // Contains does a field level comparison ...
            {
                attrs.XmlElements.Add(itemAttribute);

                return true;
            }

            return false;
        }

        public static bool TryGetXmlRootAttribute(this Type type, out XmlRootAttribute xmlRootAttribute)
        {
            xmlRootAttribute = (XmlRootAttribute)type.GetCustomAttribute(typeof(XmlRootAttribute));

            return xmlRootAttribute != null;
        }

        private static FieldInfo xmlOverridesTypesInfo = typeof(XmlAttributeOverrides).GetField("_types", BindingFlags.NonPublic | BindingFlags.Instance);

        public static IEnumerable<KeyValuePair<Type, Dictionary<string, XmlAttributes>>> GetTypesAttributes(this XmlAttributeOverrides xmlAttributeOverrides)
        {
            Dictionary<Type, Dictionary<string, XmlAttributes>> typesAttributes =
                (Dictionary<Type, Dictionary<string, XmlAttributes>>)xmlOverridesTypesInfo.GetValue(xmlAttributeOverrides);

            return typesAttributes;
        }

        public static Dictionary<string, XmlAttributes> GetTypeAttributes(this XmlAttributeOverrides xmlAttributeOverrides, Type type)
        {
            Dictionary<Type, Dictionary<string, XmlAttributes>> typesAttributes = (Dictionary<Type, Dictionary<string, XmlAttributes>>)xmlOverridesTypesInfo.GetValue(xmlAttributeOverrides);

            if (typesAttributes.ContainsKey(type))

                return typesAttributes[type];

            return null;
        }

        public static XmlAttributeOverrides AddXmlRootAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type type, string rootName, string rootNamespace = null)
        {
            return xmlAttributeOverrides.AddXmlRootAttribute(type, new XmlRootAttribute(rootName) { Namespace = rootNamespace });
        }

        public static XmlAttributeOverrides AddXmlRootAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type type, XmlQualifiedName rootQualifiedName)
        {
            return xmlAttributeOverrides.AddXmlRootAttribute(type, new XmlRootAttribute(rootQualifiedName.Name) { Namespace = rootQualifiedName.Namespace });
        }

        public static XmlAttributeOverrides AddXmlRootAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type type, XmlRootAttribute xmlRootAttribute)
        {
            XmlAttributes xmlAttributes = type.GetXmlAttributes(xmlAttributeOverrides);

            xmlAttributes.XmlRoot = xmlRootAttribute;

            return xmlAttributeOverrides;
        }

        public static void RemoveXmlRootAttribute(this XmlAttributeOverrides xmlAttributeOverrides, Type type)
        {
            XmlAttributes xmlAttributes = type.GetXmlAttributes(xmlAttributeOverrides);

            xmlAttributes.XmlRoot = null;
        }

        public static int GetExHashCode(this XmlAttributeOverrides xmlAttributeOverrides)
        {
            int hashCode = 17;

            foreach (Type type in xmlAttributeOverrides.GetTypesAttributes().Select(t => t.Key))
            {
                hashCode += 23 * type.FullName.GetHashCode();

                XmlAttributes xmlAttributes = xmlAttributeOverrides[type];

                if (xmlAttributes != null)

                    hashCode += 23 * xmlAttributeOverrides[type].GetExHashCode();
            }

            return hashCode;
        }

        public static int GetExHashCode(this XmlAttributes xmlAttributes)
        {
            int hashCode = 17;

            if (xmlAttributes.XmlElements != null)

                hashCode += 23 * xmlAttributes.XmlElements.GetHashCode();

            if (xmlAttributes.XmlArrayItems != null)

                hashCode += 23 * xmlAttributes.XmlArrayItems.GetHashCode();

            if (xmlAttributes.XmlAnyElements != null)

                hashCode += 23 * xmlAttributes.XmlAnyElements.GetHashCode();

            if (xmlAttributes.XmlArray != null)

                hashCode += 23 * xmlAttributes.XmlArray.GetHashCode();

            if (xmlAttributes.XmlAttribute != null)

                hashCode += 23 * xmlAttributes.XmlAttribute.GetHashCode();

            if (xmlAttributes.XmlText != null)

                hashCode += 23 * xmlAttributes.XmlText.GetHashCode();

            if (xmlAttributes.XmlEnum != null)

                hashCode += 23 * xmlAttributes.XmlEnum.GetHashCode();

            hashCode += 23 * xmlAttributes.XmlIgnore.GetHashCode();

            hashCode += 23 * xmlAttributes.Xmlns.GetHashCode();

            if (xmlAttributes.XmlDefaultValue != null)

                hashCode += 23 * xmlAttributes.XmlDefaultValue.GetHashCode();

            if (xmlAttributes.XmlRoot != null)

                hashCode += 23 * xmlAttributes.XmlRoot.GetHashCode();

            if (xmlAttributes.XmlText != null)

                hashCode += 23 * xmlAttributes.XmlText.GetHashCode();

            if (xmlAttributes.XmlAnyAttribute != null)

                hashCode += 23 * xmlAttributes.XmlAnyAttribute.GetHashCode();

            if (xmlAttributes.XmlChoiceIdentifier != null)

                hashCode += 23 * xmlAttributes.XmlChoiceIdentifier.GetHashCode();

            hashCode += 23 * xmlAttributes.XmlIgnore.GetHashCode();

            return hashCode;
        }

        private static XmlAttributes GetXmlAttributes(this Type type, XmlAttributeOverrides xmlAttributeOverrides)
        {
            XmlAttributes xmlAttributes = xmlAttributeOverrides[type];

            if (xmlAttributes == null)
            {
                xmlAttributes = new XmlAttributes();

                xmlAttributeOverrides.Add(type, xmlAttributes);
            }

            return xmlAttributes;
        }
    }
}

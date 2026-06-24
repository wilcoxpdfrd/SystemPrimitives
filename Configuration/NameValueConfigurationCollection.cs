using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Text;

namespace AllVerge.SystemPrimitives.Configuration
{
    public class NameValueConfigurationCollection : KeyValueConfigurationCollection
    {
        NameValueCollection innerCollection;

        public NameValueConfigurationCollection(NameValueCollection collection)
        {
            this.innerCollection = collection;
        }

        public new KeyValueConfigurationElement this[string key]
        {
            get
            {
                return new KeyValueConfigurationElement(key, innerCollection[key]);
            }
        }

        public new string[] AllKeys
        {
            get
            {
                return innerCollection.AllKeys;
            }
        }

        protected override void BaseAdd(ConfigurationElement element)
        {
            KeyValueConfigurationElement keyValue = element as KeyValueConfigurationElement;

            innerCollection.Add(keyValue.Key, keyValue.Value);
        }

        protected override void BaseAdd(int index, ConfigurationElement element)
        {
            KeyValueConfigurationElement keyValue = element as KeyValueConfigurationElement;

            innerCollection.Add(keyValue.Key, keyValue.Value);
        }

        public new void Clear()
        {
            innerCollection.Clear();
        }

        public new void Remove(string key)
        {
            innerCollection.Remove(key);
        }

    }
}

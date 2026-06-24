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
    public class ObjectLogFormatterConfigurationCollection : ConfigurationElementCollection
    {
        /// <summary>
        /// 
        /// </summary>
        public ObjectLogFormatterConfigurationCollection() { }

        /// <summary>
        /// 
        /// </summary>
        public override ConfigurationElementCollectionType CollectionType
        {
            get
            {
                return ConfigurationElementCollectionType.AddRemoveClearMap;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override ConfigurationElement CreateNewElement()
        {
            return new ObjectLogFormatterConfigurationElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        protected override Object GetElementKey(ConfigurationElement element)
        {
            return ((ObjectLogFormatterConfigurationElement)element).LogFormatterFactoryType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ObjectLogFormatterConfigurationElement this[int index]
        {
            get
            {
                return (ObjectLogFormatterConfigurationElement)BaseGet(index);
            }
            set
            {
                if (BaseGet(index) != null)
                {
                    BaseRemoveAt(index);
                }
                BaseAdd(index, value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public int IndexOf(ObjectLogFormatterConfigurationElement element)
        {
            return BaseIndexOf(element);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        public void Add(ObjectLogFormatterConfigurationElement element)
        {
            BaseAdd(element);

            // Your custom code goes here.

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        protected override void BaseAdd(ConfigurationElement element)
        {
            BaseAdd(element, false);

            // Your custom code goes here.

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        public void Remove(ObjectLogFormatterConfigurationElement element)
        {
            if (BaseIndexOf(element) >= 0)
            {
                BaseRemove(element.LogFormatterFactoryType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void RemoveAt(int index)
        {
            BaseRemoveAt(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void Remove(string name)
        {
            BaseRemove(name);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            BaseClear();
        }
    }
}
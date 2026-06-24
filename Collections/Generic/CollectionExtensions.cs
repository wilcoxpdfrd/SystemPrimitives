using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace System.Collections.Generic
{
    public static class CollectionExtensions
    {
        public static bool TryGetProperty<TProperty>(this IDictionary<String, Object> properties, string name, out TProperty property)
        {
            // try get property of actual type TProperty 

            if (properties.TryGetValue(name, out Object obj))
            {
                if (obj is TProperty)
                {
                    property = (TProperty)obj;
                    return true;
                }
            }

            // try get property of type castable to TProperty 

            if (properties.TryGetValue(name, out dynamic dyn))
            {
                try
                {
                    property = (TProperty)dyn;

                    return true;
                }
                catch (InvalidCastException)
                {
                }
                catch (Exception e)
                {
                    throw e;
                }
            }

            property = default(TProperty);

            return false;
        }
    }
}

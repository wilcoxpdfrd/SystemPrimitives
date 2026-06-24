using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Collections
{
    public class CollectionUtils
    {
        public static IEnumerable<T> ToEnumerable<T>(params T[] items)
        {
            return items;
        }

        public static T[] ToArray<T>(params T[] items)
        {
            return items;
        }
    }
}

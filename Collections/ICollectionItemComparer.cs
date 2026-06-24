using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections
{
    public interface ICollectionItemComparer<T> : IEqualityComparer<T>, IComparer<T>
    {
    }
}

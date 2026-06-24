using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives
{
    public interface IFixed
    {
        bool IsWriteable { get; }
        bool IsReadOnly { get; }
        Fixable ConstructorParameter { get; }
        IDisposable GetNotFixedCriticalRegion();
    }
}

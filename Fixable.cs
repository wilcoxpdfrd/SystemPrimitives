using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

using System.Collections;

namespace AllVerge.SystemPrimitives
{
    public enum Fixable
    {
        FixOnDeserialized,
        FixOnRead,
        AlwaysFixed,
        NeverFixed
    }
}

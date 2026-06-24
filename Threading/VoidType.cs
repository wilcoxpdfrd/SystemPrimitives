using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace AllVerge.SystemPrimitives.Threading
{
    // Mimics System.Threading.Tasks.VoidTaskResult
    [StructLayout(LayoutKind.Sequential, Size = 1)]
    public struct VoidType
    {
        public static readonly VoidType Void = new VoidType();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives
{
    public interface IFixable
    {
        /// <summary>
        /// Fixes the object.
        /// </summary>
        /// <param name="isFixed">Establishes whether the object is always fixed (true), never fixed (false), or initially not fixed (and writeable) (null) until the first member of the object is read, upon which the object becomes fixed thereafter.</param>
        /// <returns>Previous value of IsFixed</returns>
        void SetFixed(bool? @fixed = true);
        /// <summary>
        /// Indicates the fixed status of the object.
        /// </summary>
        IFixed Fixed { get; }
    }

    public static class FixableExtensions
    {
        public static IDisposable GetNotFixedCriticalRegion(this IFixable fixable)
        {
            return fixable.Fixed.GetNotFixedCriticalRegion();
        }
    }
}

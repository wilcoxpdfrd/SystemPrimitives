using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Diagnostics
{
    public class DoubleIndicator : TypedIndicator
    {
        private double value;

        public DoubleIndicator(string categoryName, string instanceName, string name, string measurement, double value) : base(categoryName, instanceName, name, measurement)
        {
            this.value = value;
        }

        public double Value
        {
            get
            {
                return this.value;
            }
        }
    }
}

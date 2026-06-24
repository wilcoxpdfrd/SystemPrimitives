using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Runtime
{
    public static class RuntimeExtensions
    {
        public static ICountdownTimer StartCountdown(this TimeSpan timeSpan)
        {
            return new TimeoutHelper(timeSpan);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using AllVerge.SystemPrimitives.Runtime;

namespace AllVerge.SystemPrimitives.Threading
{
    public static class Waiter
    {
        public static async Task WhenConditionMetOrTimeoutDo(this TimeSpan timeout, Func<bool> conditionMetPredicate, Action action)
        {
            int totalSeconds = (int)((timeout.TotalMilliseconds / 1000) + 0.5);

            TimeSpan interval = totalSeconds > 1 ? TimeSpan.FromSeconds(1) : TimeSpan.FromMilliseconds(100);

            TimeoutHelper timeoutHelper = new TimeoutHelper(timeout);

            await WaitUntilConditionMetOrTimeout(timeoutHelper, interval, conditionMetPredicate);

            action();
        }

        private static async Task WaitUntilConditionMetOrTimeout(TimeoutHelper timeoutHelper, TimeSpan interval, Func<bool> conditionMetPredicate)
        {
            if (!conditionMetPredicate() && timeoutHelper.RemainingTime() > TimeSpan.Zero)
            {
                await Task.Delay(interval);

                await WaitUntilConditionMetOrTimeout(timeoutHelper, interval, conditionMetPredicate);
            }
        }
    }
}

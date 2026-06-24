// Copyright(c) 2023 AllVerge.net / Paul Wilcox

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading.Tasks
{
    /// <summary>
    /// Encapsulates a <see cref="Task{TResult}"/> (accessible at <see cref="CompletionTask"/> that completes after a delay that can be extended using <see cref="ExtendDelay(TimeSpan)."/>
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    public class SlidingDelayTask<TResult>
    {
        private Func<TResult> resultFunc;
        private DateTime startDelay;
        private TimeSpan currentDelay;
        private TimeSpan nextDelay;
        private CancellationToken cancellationToken;
        private Task currentDelayTask;
        private TaskCompletionSource<TResult> tcs;

        /// <summary>
        /// Creates a <see cref="SlidingDelayTask{TResult}"/>.
        /// </summary>
        /// <param name="result">A function that returns the result.</param>
        /// <param name="delay">The initial delay.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/> with which to interrupt the delay.</param>
        public SlidingDelayTask(Func<TResult> result, TimeSpan delay, CancellationToken cancellationToken)
        {
            ValidateDelay(delay);
            resultFunc = result;
            startDelay = DateTime.Now;
            currentDelay = TimeSpan.Zero;
            nextDelay = delay;
            this.cancellationToken = cancellationToken;
            tcs = new TaskCompletionSource<TResult>();
            Next(tcs.Task);
        }

        /// <summary>
        /// The <see cref="Task{TResult}"/> that completes when the delay is reached, or when the <see cref="CancellationToken"/> passed to the constructor is signalled.
        /// </summary>
        public Task<TResult> CompletionTask => tcs.Task;

        private void Next(Task antecendent)
        {
            if (antecendent.IsCanceled)
            {
                currentDelayTask = null;
                if (!tcs.Task.IsCompleted)
                    tcs.SetCanceled();
            }
            else if (nextDelay == TimeSpan.Zero)
            {
                currentDelayTask = null;
                if (!tcs.Task.IsCompleted)
                    tcs.SetResult(resultFunc());
            }
            else
            {
                currentDelay = nextDelay;
                startDelay = DateTime.Now;
                nextDelay = TimeSpan.Zero;
                currentDelayTask = Task.Delay(currentDelay, cancellationToken).ContinueWith(t => Next(t));
            }
        }

        /// <summary>
        /// Extends the delay after which the <see cref="CompletionTask"/> completes.
        /// </summary>
        /// <param name="delay"></param>
        public void ExtendDelay(TimeSpan delay)
        {
            ValidateDelay(delay);
            if (tcs.Task.IsCompleted)
                throw new InvalidOperationException($"Cannot extend the delay of a {nameof(SlidingDelayTask<TResult>)} that has already completed.");
            TimeSpan currentElapsed = DateTime.Now.Subtract(startDelay);
            TimeSpan currentRemaining = currentDelay - currentElapsed;
            nextDelay = delay - currentRemaining;
        }


        public void CompleteWithoutDelay()
        {
            nextDelay = TimeSpan.Zero;
            Next(currentDelayTask);
        }

        private static void ValidateDelay(TimeSpan delay)
        {
            if (delay < TimeSpan.Zero)
                throw new ArgumentException($"Argument cannot be less than {nameof(TimeSpan.Zero)}", nameof(delay));
        }
    }
}

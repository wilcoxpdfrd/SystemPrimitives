using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Diagnostics;

namespace AllVerge.SystemPrimitives.Diagnostics
{
    /// <summary>
    /// Aggregation class to collect recurring work performance indicators.
    /// </summary>
    public class RecurringWorkDiagnostics 
    {
        private class KPIsAccumulator
        {
            public long Requests;
            public TimeSpan Mean;
            public TimeSpan Max;
            public TimeSpan Min;
            internal int accumluateRetryRequests;
            internal int accumluateRetries;
            internal int maxAccumulateRetries;

            public KPIsAccumulator()
            {
                this.Requests = 0;
                this.Mean = TimeSpan.Zero;
                this.Max = TimeSpan.Zero;
                this.Min = TimeSpan.MaxValue;
                this.accumluateRetryRequests = 0;
                this.accumluateRetries = 0;
                this.maxAccumulateRetries = 0;
            }

            public KPIsAccumulator(KPIsAccumulator kpisAccumulator)
            {
                this.Requests = kpisAccumulator.Requests;
                this.Mean = kpisAccumulator.Mean;
                this.Max = kpisAccumulator.Max;
                this.Min = kpisAccumulator.Min;
                this.accumluateRetryRequests = kpisAccumulator.accumluateRetryRequests;
                this.accumluateRetries = kpisAccumulator.accumluateRetries;
                this.maxAccumulateRetries = kpisAccumulator.maxAccumulateRetries;
            }

            public KPIsAccumulator AccumulateWorkDurations(TimeSpan duration, int accumulateRetries)
            {
                KPIsAccumulator computedAccumulator = new KPIsAccumulator(this);

                computedAccumulator.Requests++;

                if (accumulateRetries > 0)
                {
                    computedAccumulator.accumluateRetryRequests++;

                    computedAccumulator.accumluateRetries += accumulateRetries;

                    if (accumulateRetries > computedAccumulator.maxAccumulateRetries)

                        computedAccumulator.maxAccumulateRetries = accumulateRetries;
                }

                if (computedAccumulator.Max.CompareTo(duration) < 0)

                    computedAccumulator.Max = duration;

                if (computedAccumulator.Min.CompareTo(duration) > 0)

                    computedAccumulator.Min = duration;

                //XX --> average at iteration n+1
                //n --> iteration count
                //v --> new value (at iteration n+1)
                //X -- average at interation n

                //XX = X + ((v-X)/(n+1))

                computedAccumulator.Mean = 
                    computedAccumulator.Mean.Add(TimeSpan.FromTicks(duration.Subtract(computedAccumulator.Mean).Ticks / computedAccumulator.Requests));

                return computedAccumulator;
            }
        }

        private const int BASE_RETRY = 10;
        private const int MAX_RETRY_COUNT = 16;
        private const int MAX_RETRY_CEILING = 10;
        private const int MAX_READ_RETRY_COUNT = 16;

        private string categoryName;
        private string appliesToUri;

        private DateTime started;
        private KPIsAccumulator kpisAccumulator;
        private long failed;

        private int readCount;
        [ThreadStatic]
        private static int threadStaticRetryCount;
        [ThreadStatic]
        private static Random threadStaticRandom;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecurringWorkDiagnostics"/> class.
        /// </summary>
        protected RecurringWorkDiagnostics()
        {
            this.started = DateTime.Now;
            this.failed = 0;
            this.readCount = 0;

            this.kpisAccumulator =
                new KPIsAccumulator();

            this.Enabled = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecurringWorkDiagnostics"/> class.
        /// </summary>
        /// <param name="categoryName">The work category name.</param>
        /// <param name="appliesToUri">The work instance name.</param>
        public RecurringWorkDiagnostics(string categoryName, string appliesToUri) : this()
        {
            this.categoryName = categoryName;
            this.appliesToUri = appliesToUri;
        }

        /// <summary>
        /// Sets or gets a value that determines whether or not collecting recurring work diagnostics is enabled.
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// The Uri that identifies the recurring work.
        /// </summary>
        public string AppliesToUri
        {
            get { return this.appliesToUri; }
        }

        /// <summary>
        /// The time work diagnostics was enabled.
        /// </summary>
        public DateTime Started
        {
            get { return this.started; }
        }

        /// <summary>
        /// The number of successful work requests since diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public long Requests
        {
            get { return kpisAccumulator.Requests; }
        }

        /// <summary>
        /// The number of failed work requests since diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public long Failed
        {
            get { return this.failed; }
        }

        /// <summary>
        /// The percentage of requests having failed since work diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public int ErrorRate
        {
            get
            {
                return CalculateErrorRate(this.Requests, this.Failed);
            }
        }

        /// <summary>
        /// The mean time to complete all work requests since diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public TimeSpan Mean
        {
            get { return kpisAccumulator.Mean; }
        }

        /// <summary>
        /// The maximum time to complete all work requests since diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public TimeSpan Max
        {
            get { return kpisAccumulator.Max; }
        }

        /// <summary>
        /// The minimum time to complete all work requests since diagnostics was enabled.
        /// </summary>
        /// <seealso cref="Started"/>
        public TimeSpan Min
        {
            get { return kpisAccumulator.Min; }
        }

        /// <summary>
        /// Returns a instance of the type or derived from the type <see cref="RecurringWorkDiagnostics"/>.
        /// </summary>
        /// <returns></returns>
        protected virtual RecurringWorkDiagnostics GetNewInstance()
        {
            return new RecurringWorkDiagnostics();
        }

        /// <summary>
        /// Override to return an array of concrete <see cref="IIndicator"/> that aggregate work requests diagnostics.
        /// </summary>
        protected virtual IIndicator[] ReadIndicators()
        {
            List<IIndicator> indicators = new List<IIndicator>();

            indicators.Add(new DateTimeIndicator(this.categoryName, this.appliesToUri, "StartTime", "DiagnosticPeriod", this.started));
            indicators.Add(new LongIndicator(this.categoryName, this.appliesToUri, "RequestsFaulted", "ItemCount", this.failed));
            indicators.Add(new LongIndicator(this.categoryName, this.appliesToUri, "RequestsSucceeded", "ItemCount", this.kpisAccumulator.Requests));
            indicators.Add(new TimespanIndicator(this.categoryName, this.appliesToUri, "MaxResponseTime", "Milliseconds", this.kpisAccumulator.Max));
            indicators.Add(new TimespanIndicator(this.categoryName, this.appliesToUri, "MeanResponseTime", "Milliseconds", this.kpisAccumulator.Mean));
            indicators.Add(new TimespanIndicator(this.categoryName, this.appliesToUri, "MinResponseTime", "Milliseconds", this.kpisAccumulator.Min));

            return indicators.ToArray();
        }

        /// <summary>
        /// Called by the work runtime to accumulate successful work requests.
        /// </summary>
        /// <param name="duration">The time to comple the request.</param>
        public void AccumulateSuccesses(TimeSpan duration)
        {
            if (!this.Enabled)

                return;

            KPIsAccumulator initialValue, computedValue;

            threadStaticRetryCount = 0;

            do
            {
                initialValue = kpisAccumulator;

                computedValue = initialValue.AccumulateWorkDurations(duration, threadStaticRetryCount);

                threadStaticRetryCount++;
            }
            while (AccumulateRetryDelay(initialValue, computedValue, threadStaticRetryCount));
        }

        private bool AccumulateRetryDelay(KPIsAccumulator initialValue, KPIsAccumulator computedValue, int threadStaticRetryCount)
        {
            if (initialValue != Interlocked.CompareExchange<KPIsAccumulator>(ref kpisAccumulator, computedValue, initialValue))
            {
                // wait using exponential backoff based on a 10 ms base delay

                if (threadStaticRetryCount > 0)
                {
                    if (threadStaticRetryCount == MAX_RETRY_COUNT)
                        return false;

                    int retryCount = threadStaticRetryCount;

                    if (retryCount > MAX_RETRY_CEILING)
                        retryCount = MAX_RETRY_CEILING;

                    int wait = GetWaitTime(retryCount);

                    Thread.Sleep(wait);
                }

                return true;
            }

            return false;
        }

        private static int GetWaitTime(int retryCount)
        {
            //http://en.wikipedia.org/wiki/Exponential_backoff

            //http://blog.linqexchange.com/index.php/how-to-generate-a-random-sequence-with-linq/
            //return Enumerable.Range(0, (int)Math.Pow(2, retryCount) - 1).OrderBy(n => Guid.NewGuid()).First() * BASE_RETRY;

            return NextRandom((int)Math.Pow(2, retryCount) - 1) * BASE_RETRY;
        }

        private static int NextRandom(int maxValue)
        {
            if (threadStaticRandom == null)
                threadStaticRandom = new Random(Thread.CurrentThread.ManagedThreadId);

            // Add 1 to maxValue as random.Next excludes MaxValue.
            return threadStaticRandom.Next(maxValue + 1);
        }

        /// <summary>
        /// Called by the work runtime to accumulate failured work requests.
        /// </summary>
        public void AccumulateFailures()
        {
            if (!this.Enabled)

                return;

            Interlocked.Increment(ref failed);
        }

        /// <summary>
        /// Attempts to read diagnostic indicators in a thread safe manner.
        /// </summary>
        /// <returns><see cref="Array"/> of <see cref="IIndicator"/>, or null, if the read operation timeed out.</returns>
        public IIndicator[] TryReadIndicators()
        {
            int initialReadCount, computedReadCount, retryCount;

            IIndicator[] indicators = null;

            retryCount = 0;

            do
            {
                if (retryCount == MAX_READ_RETRY_COUNT)

                    break;

                initialReadCount = readCount;

                computedReadCount = readCount + 1;

                indicators = this.ReadIndicators();

                retryCount++;
            }
            while (initialReadCount != Interlocked.CompareExchange(ref readCount, computedReadCount, initialReadCount));

            return indicators;
        }

        /// <summary>
        /// Calculates the error rate given <paramref name="requests"/> and <paramref name="failed"/>.
        /// </summary>
        /// <param name="requests">The number of successful work requests.</param>
        /// <param name="failed">The number of failed work requests.</param>
        /// <returns>The calculated error rate.</returns>
        private static int CalculateErrorRate(long requests, long failed)
        {
            long total = requests + failed;

            if (total > 0)

                return (int)(((double)failed / (double)total) * 100);

            return 0;
        }
    }
}

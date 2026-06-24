using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading
{
    using AllVerge.SystemPrimitives.Logging;

    public abstract class WorkerProcess<WorkItem> : IDisposable where WorkItem : class
    {
        private static readonly TimeSpan RETRY_NEVER_TIMESPAN = TimeSpan.FromMilliseconds(-1);
        private static readonly TimeSpan RETRY_AFTER_TIMESPAN = TimeSpan.FromSeconds(10);

        private string workerProcessType;
        private bool? isRunning;
        private bool isReadyToWork;
        private Type loggerType;
        private Logger logger;
        private Timer waitReadyTimer;
        private BlockingCollection<WorkItem> itemQueue;
        private CancellationTokenSource cancellationTokenSource;

        public WorkerProcess() : this(typeof(WorkerProcess<WorkItem>))
        {
        }

        public WorkerProcess(Type loggerType)
        {
            this.workerProcessType = this.GetType().Name;

            this.isReadyToWork = false;

            this.loggerType = loggerType;

            this.cancellationTokenSource = new CancellationTokenSource();

            this.itemQueue = new BlockingCollection<WorkItem>();

            waitReadyTimer = new Timer(WaitReadyCallBack, this, RETRY_NEVER_TIMESPAN, RETRY_NEVER_TIMESPAN);
        }

        protected bool IsRunning
        {
            get
            {
                return this.isRunning == true;
            }
        }

        protected bool IsReadyToWork
        {
            get
            {
                return this.IsRunning && this.isReadyToWork;
            }
        }

        public string WorkerProcessType
        {
            get
            {
                return workerProcessType;
            }
        }

        protected Logger LocalLogger
        {
            get
            {
                if (this.logger == null)

                    this.logger = Logger.GetInstance(this.loggerType);

                return this.logger;
            }
        }

        protected abstract bool IsReadyToWorkCheck();

        public void Start()
        {
            this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} starting.", this.workerProcessType);

            if (this.isRunning == null)
            {
                OnInit();

                this.isRunning = false;

                LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} intialized.", this.workerProcessType);
            }

            if (this.isRunning == false)
            {
                this.OnStart();
            }

            this.isRunning = true;

            this.waitReadyTimer.Change(TimeSpan.Zero, RETRY_AFTER_TIMESPAN);
        }

        protected virtual void OnInit()
        {
        }

        protected virtual void OnStart()
        {
        }

        public void Stop()
        {
            this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} stopping.", this.workerProcessType);

            this.OnStop();

            this.isRunning = false;

            this.waitReadyTimer.Change(RETRY_NEVER_TIMESPAN, RETRY_NEVER_TIMESPAN);
        }

        protected virtual void OnStop()
        {
        }

        public void EnqueueWorkItem(WorkItem item)
        {
            this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item enqueued.", this.workerProcessType);

            this.itemQueue.Add(item);
        }

        private void DequeuedCallBack()
        {
            this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item dequeued.", this.workerProcessType);
        }

        public void ShutDown()
        {
            this.Stop();

            this.OnShutdown();

            this.cancellationTokenSource.Cancel();

            LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} shutdown.", this.workerProcessType);
        }

        protected virtual void OnShutdown()
        {
        }

        private static void BeginWait(WorkerProcess<WorkItem> t)
        {
            if (t.IsReadyToWork)

                BeginWaitForWorkItem(t);

            else if (t.IsRunning)

                BeginWaitForReadiness(t);
        }


        private static void BeginWaitForReadiness(WorkerProcess<WorkItem> t)
        {
            t.LocalLogger.Log(LoggerType.Info, Severity.WARN, "{0} not ready to work. Begin ready wait.", t.workerProcessType);

            t.waitReadyTimer.Change(RETRY_AFTER_TIMESPAN, RETRY_AFTER_TIMESPAN);
        }

        private static void EndWaitForReadiness(WorkerProcess<WorkItem> t)
        {
            t.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} ready to work.", t.workerProcessType);

            t.waitReadyTimer.Change(RETRY_NEVER_TIMESPAN, RETRY_NEVER_TIMESPAN);
        }

        private static void BeginWaitForWorkItem(WorkerProcess<WorkItem> t)
        {
            t.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} waiting for work item.", t.workerProcessType);

            TaskCompletionSource<WorkItem> tcs = new TaskCompletionSource<WorkItem>(t);

            WorkItemAvailableCallBack(tcs.Task);

            if (t.itemQueue.TryTake(out var item, (int)TimeSpan.MaxValue.TotalMilliseconds, t.cancellationTokenSource.Token))
            {
                t.DequeuedCallBack();

                tcs.SetResult(item);
            }
            else

                tcs.SetCanceled();
        }

        private static async void WorkItemAvailableCallBack(IAsyncResult ar)
        {
            Task<WorkItem> workItemTask = (Task<WorkItem>)ar;

            WorkerProcess<WorkItem> t = (WorkerProcess<WorkItem>)ar.AsyncState;

            bool workAvailable;

            try
            {
                await workItemTask;
                
                if (workItemTask.IsFaulted)

                    throw workItemTask.Exception;

                workAvailable = workItemTask.Status == TaskStatus.RanToCompletion;

                if (workAvailable)

                    t.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item available.", t.workerProcessType);

                else

                    t.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item not available.", t.workerProcessType);
            }
            catch (Exception e)
            {
                t.LocalLogger.Log(e);

                t.LocalLogger.Log(LoggerType.Info, Severity.ERROR, "End wait for work item faulted - see Exception log.");

                workAvailable = false;
            }

            WorkItem item = workItemTask.Result;

            while (workAvailable)
            {
                t.TryCompleteWork(item, t.TryCompleteWorkCallBack);

                workAvailable = t.isReadyToWork && t.itemQueue.Count > 0;

                item = t.itemQueue.Take();
            }

            BeginWait(t);
        }

        private void TryCompleteWorkCallBack(WorkItem item, bool workItemCompleted)
        {
            if (workItemCompleted)
            {
                this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item completed.", this.workerProcessType);
            }
            else
            {
                this.LocalLogger.Log(LoggerType.Info, Severity.TRACE, "{0} work item did not complete.  Enqueueing work item.", this.workerProcessType);

                this.isReadyToWork = false;

                this.EnqueueWorkItem(item);
            }
        }

        protected abstract void TryCompleteWork(WorkItem item, Action<WorkItem, bool> completedCallBack);

        private static void WaitReadyCallBack(object state)
        {
            WorkerProcess<WorkItem> t = (WorkerProcess<WorkItem>)state;

            t.isReadyToWork = t.IsReadyToWorkCheck();

            if (t.IsReadyToWork)
            {
                EndWaitForReadiness(t);

                BeginWaitForWorkItem(t);
            }
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (this.IsRunning)

                        this.ShutDown();

                    this.waitReadyTimer.Dispose();

                    this.itemQueue.Dispose();
                }

                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }
        #endregion
    }
}

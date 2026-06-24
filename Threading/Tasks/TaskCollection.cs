// Copyright(c) 2023 AllVerge.net / Paul Wilcox

using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading.Tasks
{
    /// <summary>
    /// A Task that runs until it is cancelled <em>and</em> all of it's child tasks are completed.  
    /// </summary>
    /// <remarks>
    /// Child tasks can be added to the collection until it is cancelled, at which point, 
    /// <see cref="TryAdd(Task)"/> will no longer accept new tasks.
    /// Child tasks are removed from the collection once they have completed.
    /// If a child task faulted or was cancelled, the corresponding exception will be available 
    /// in the <see cref="Exceptions"/> (<see cref="AggregateException"/>) property.  
    /// Accessing this property will clear the aggregated exception(s).  
    /// </remarks>
    public sealed class TaskCollection : Task, ITaskCompletionAction
	{
		private readonly List<Task> m_tasks;
		private WhenAllCompletedRunner result;
        private int m_count;

		public TaskCollection(CancellationToken cancellationToken) : 
			this(PrepareRunnerAction(cancellationToken, out WhenAllCompletedRunner result), cancellationToken)
        {
			result.Parent = this;
			this.result = result;
		}

		private TaskCollection(Action action, CancellationToken cancellationToken) :
			base(action, cancellationToken)
		{
			m_tasks = new List<Task>();
			m_count = 0;
		}

		public AggregateException Exceptions
		{
			get
			{
				return this.result.ExceptionsHolder.CreateExceptionObject();
			}
		}

		class WhenAllCompletedRunner
        {
            private CancellationToken cancellationToken;
            public CancellationTokenSource WhenAllCompletedCancellationTokenSource { get; }
			public TaskCanceledException TaskCanceledException { get; set; }
			public TaskExceptionHolder ExceptionsHolder { get; set; }
			public TaskCollection Parent { get; internal set; }
            public bool IsCancellationRequested { get; private set; }

            public WhenAllCompletedRunner(CancellationToken cancellationToken)
            {
				this.cancellationToken = cancellationToken;
				this.WhenAllCompletedCancellationTokenSource = new CancellationTokenSource();
            }

			public void Run()
            {
				WaitHandle.WaitAny(new[] { this.cancellationToken.WaitHandle });

				this.IsCancellationRequested = true;

                try
                {
					WaitHandle.WaitAny(new[] { WhenAllCompletedCancellationTokenSource.Token.WaitHandle });
				}
                catch (ObjectDisposedException)
                {
                }

				if (this.cancellationToken.IsCancellationRequested)
                {
					this.TaskCanceledException = new TaskCanceledException(this.Parent);
                }

				Exception exceptions = GetExceptions(true);

				if (exceptions != null)
				{
					this.ExceptionsHolder.SetExceptionsObservedStatus(true);

					throw exceptions;
				}
			}

			private AggregateException GetExceptions(bool includeTaskCanceledExceptions)
			{
				if (this.ExceptionsHolder.ContainsFaultList)
				{
					return this.ExceptionsHolder.CreateExceptionObject(calledFromFinalizer: false, TaskCanceledException);
				}
				if (includeTaskCanceledExceptions && TaskCanceledException != null)
				{
					return new AggregateException(TaskCanceledException);
				}
				return null;
			}
		}

		private static Action PrepareRunnerAction(CancellationToken cancellationToken, out WhenAllCompletedRunner result)
		{
			result = new WhenAllCompletedRunner(cancellationToken);

			return result.Run;
		}

		public void AddRange(params Task[] tasks)
        {
			AddRange((IEnumerable<Task>)tasks);
        }

		public void AddRange(IEnumerable<Task> tasks)
		{
			foreach (Task task in tasks)
			{
				TryAdd(task);
			}
		}

		public bool TryAdd(Task task)
        {
			if (this.result.IsCancellationRequested)

				return false;

			if (task.IsCompleted)

				TrySetExceptionResult(task);

			else
            {
				task.ContinueWith(t => this.RemoveTask(t));

				m_tasks.Add(task);

				Interlocked.Increment(ref m_count);
			}

			return true;
        }

		public void RemoveTask(Task completedTask)
		{
			if (m_tasks.Remove(completedTask))
            {
                TrySetExceptionResult(completedTask);

                if (Interlocked.Decrement(ref m_count) == 0)
                {
                    this.result.WhenAllCompletedCancellationTokenSource.Cancel();
                }
            }
        }

        private void TrySetExceptionResult(Task completedTask)
        {
            if (completedTask.IsFaulted)
            {
                if (this.result.ExceptionsHolder == null)
                {
                    this.result.ExceptionsHolder = new TaskExceptionHolder(this);
                }

                this.result.ExceptionsHolder.Add(completedTask.Exception.InnerExceptions, false);
            }
            else if (completedTask.IsCanceled)
            {
                if (this.result.ExceptionsHolder == null)
                {
                    this.result.ExceptionsHolder = new TaskExceptionHolder(this);
                }

                this.result.ExceptionsHolder.Add(new TaskCanceledException(completedTask), true);
            }
        }
    }
}

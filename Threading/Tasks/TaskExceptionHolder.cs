// Copyright(c) 2023 AllVerge.net / Paul Wilcox

using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Threading.Tasks
{
	internal class TaskExceptionHolder
	{
		private static readonly bool s_failFastOnUnobservedException = ShouldFailFastOnUnobservedException();

		private static volatile bool s_domainUnloadStarted;

		private static volatile EventHandler s_adUnloadEventHandler;

		private readonly Task m_task;

		private volatile List<ExceptionDispatchInfo> m_faultExceptions;

		private bool m_exceptionsObserved;

		private ExceptionDispatchInfo m_cancellationException;

		private volatile bool m_isHandled;

        internal bool ContainsFaultList => m_faultExceptions != null;

		internal TaskExceptionHolder(Task task)
		{
			m_task = task;
			EnsureADUnloadCallbackRegistered();
		}

		private static bool ShouldFailFastOnUnobservedException()
		{
			return false;
		}

		private static void EnsureADUnloadCallbackRegistered()
		{
			if (s_adUnloadEventHandler == null && Interlocked.CompareExchange(ref s_adUnloadEventHandler, AppDomainUnloadCallback, null) == null)
			{
				AppDomain.CurrentDomain.DomainUnload += s_adUnloadEventHandler;
			}
		}

        internal void SetExceptionsObservedStatus(bool observed)
        {
			m_exceptionsObserved = observed;
		}

        private static void AppDomainUnloadCallback(object sender, EventArgs e)
		{
			s_domainUnloadStarted = true;
		}

		~TaskExceptionHolder()
		{
			if (m_faultExceptions != null && (!m_isHandled && (!Environment.HasShutdownStarted && (!AppDomain.CurrentDomain.IsFinalizingForUnload() && !s_domainUnloadStarted))))
			{
				foreach (ExceptionDispatchInfo faultException in m_faultExceptions)
				{
					Exception sourceException = faultException.SourceException;
					AggregateException ex = sourceException as AggregateException;
					if (ex != null)
					{
						AggregateException ex2 = ex.Flatten();
						foreach (Exception innerException in ex2.InnerExceptions)
						{
							if (innerException is ThreadAbortException)
							{
								return;
							}
						}
					}
					else
					{
						if (sourceException is ThreadAbortException)
						{
							return;
						}
					}
				}
				AggregateException ex3 = new AggregateException(Resources.TaskExceptionHolder_UnhandledException, m_faultExceptions.Select(f => f.SourceException));
				//UnobservedTaskExceptionEventArgs unobservedTaskExceptionEventArgs = new UnobservedTaskExceptionEventArgs(ex3);
				//TaskScheduler.PublishUnobservedTaskException(m_task, unobservedTaskExceptionEventArgs);
				//if (s_failFastOnUnobservedException && !unobservedTaskExceptionEventArgs.Observed)
				if (s_failFastOnUnobservedException && !m_exceptionsObserved)
				{
					throw ex3;
				}
			}
		}

		internal void Add(object exceptionObject, bool representsCancellation)
		{
			if (representsCancellation)
			{
				SetCancellationException(exceptionObject);
			}
			else
			{
				AddFaultException(exceptionObject);
			}
		}

		private void SetCancellationException(object exceptionObject)
		{
			OperationCanceledException ex = exceptionObject as OperationCanceledException;
			if (ex == null)
			{
				ExceptionDispatchInfo exceptionDispatchInfo = m_cancellationException = (exceptionObject as ExceptionDispatchInfo);
			}
			else
			{
				m_cancellationException = ExceptionDispatchInfo.Capture(ex);
			}
			MarkAsHandled(calledFromFinalizer: false);
		}

		private void AddFaultException(object exceptionObject)
		{
			List<ExceptionDispatchInfo> list = m_faultExceptions;
			if (list == null)
			{
				list = (m_faultExceptions = new List<ExceptionDispatchInfo>(1));
			}
			Exception ex = exceptionObject as Exception;
			if (ex != null)
			{
				list.Add(ExceptionDispatchInfo.Capture(ex));
			}
			else
			{
				ExceptionDispatchInfo exceptionDispatchInfo = exceptionObject as ExceptionDispatchInfo;
				if (exceptionDispatchInfo != null)
				{
					list.Add(exceptionDispatchInfo);
				}
				else
				{
					IEnumerable<Exception> enumerable = exceptionObject as IEnumerable<Exception>;
					if (enumerable != null)
					{
						foreach (Exception item in enumerable)
						{
							list.Add(ExceptionDispatchInfo.Capture(item));
						}
					}
					else
					{
						IEnumerable<ExceptionDispatchInfo> enumerable2 = exceptionObject as IEnumerable<ExceptionDispatchInfo>;
						if (enumerable2 == null)
						{
							throw new ArgumentException(Resources.TaskExceptionHolder_UnknownExceptionType, "exceptionObject");
						}
						list.AddRange(enumerable2);
					}
				}
			}
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					Type type = list[num].SourceException.GetType();
					if (type != typeof(ThreadAbortException) && type != typeof(AppDomainUnloadedException))
					{
						break;
					}
					if (num == list.Count - 1)
					{
						MarkAsHandled(calledFromFinalizer: false);
					}
					num++;
					continue;
				}
				return;
			}
			MarkAsUnhandled();
		}

		private void MarkAsUnhandled()
		{
			if (m_isHandled)
			{
				GC.ReRegisterForFinalize(this);
				m_isHandled = false;
			}
		}

		internal void MarkAsHandled(bool calledFromFinalizer)
		{
			if (!m_isHandled)
			{
				if (!calledFromFinalizer)
				{
					GC.SuppressFinalize(this);
				}
				m_isHandled = true;
			}
		}

		internal AggregateException CreateExceptionObject(bool reset = true)
		{
			List<ExceptionDispatchInfo> faultExceptions = m_faultExceptions;
			if (reset)
				m_faultExceptions = null;
			else
				MarkAsHandled(false);
			return new AggregateException(faultExceptions.Select(f => f.SourceException));
		}

		internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException)
		{
			List<ExceptionDispatchInfo> faultExceptions = m_faultExceptions;
			MarkAsHandled(calledFromFinalizer);
			if (includeThisException == null)
			{
				return new AggregateException(faultExceptions.Select(f => f.SourceException));
			}
			Exception[] array = new Exception[faultExceptions.Count + 1];
			for (int i = 0; i < array.Length - 1; i++)
			{
				array[i] = faultExceptions[i].SourceException;
			}
			array[array.Length - 1] = includeThisException;
			return new AggregateException(array);
		}

		internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			List<ExceptionDispatchInfo> faultExceptions = m_faultExceptions;
			MarkAsHandled(calledFromFinalizer: false);
			return new ReadOnlyCollection<ExceptionDispatchInfo>(faultExceptions);
		}

		internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			return m_cancellationException;
		}
	}
}

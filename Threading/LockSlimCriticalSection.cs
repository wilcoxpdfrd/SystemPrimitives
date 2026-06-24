using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace AllVerge.SystemPrimitives.Threading
{
    /// <summary>
    /// Disposable wrapper around <see cref="ReaderWriterLockSlim"/> with which to safely read and write to an object of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class LockSlimCriticalSection<T> : IDisposable
    {
        /// <summary>
        /// Constant represents that the object cannot be made writable.
        /// </summary>
        public const int NO_LOCK_TIMEOUT = -2;

        private static ConcurrentDictionary<String, Tuple<ReaderWriterLockSlim, Object>> locks = new ConcurrentDictionary<string, Tuple<ReaderWriterLockSlim, object>>();

        private Tuple<ReaderWriterLockSlim, Object> tuple;
        private int readTimeout;
        private int writeTimeout;

        /// <summary>
        /// Creates an instance of <see cref="LockSlimCriticalSection{T}"/> that can be used to safely read an object.
        /// </summary>
        /// <param name="objectName">The name with which to reference the object.</param>
        /// <param name="readTimeout">The timeout (in milli-seconds) to attempt to gain a read-lock.</param>
        /// <param name="objectCreator">Optional delegate to create an instance of <typeparamref name="T"/>, if it is not already added to the internal dictionary keyed by <paramref name="objectName"/>.</param>
        public LockSlimCriticalSection(string objectName, int readTimeout, Func<T> objectCreator = null) : this(objectName, readTimeout, NO_LOCK_TIMEOUT, objectCreator)
        {
        }

        /// <summary>
        /// Creates an instance of <see cref="LockSlimCriticalSection{T}"/> that can be used to safely read and write to an object.
        /// </summary>
        /// <param name="objectName">The name with which to reference the object.</param>
        /// <param name="readTimeout">The timeout (in milli-seconds) to attempt to gain a read-lock.</param>
        /// <param name="writeTimeout">The timeout (in milli-seconds) to attempt to gain a write-lock.</param>
        /// <param name="objectCreator">Optional delegate to create an instance of <typeparamref name="T"/>, if it is not already added to the internal dictionary keyed by <paramref name="objectName"/>.</param>
        public LockSlimCriticalSection(string objectName, int readTimeout, int writeTimeout, Func<T> objectCreator = null)
        {
            if (string.IsNullOrEmpty(objectName))

                throw new ArgumentException("Must specify object name.", "objectName");

            if (!locks.ContainsKey(objectName))
            {
                if (objectCreator == null)
                
                    throw new ArgumentException(String.Format("{0} not recognized.", objectName), "objectName");

                TryAdd(objectName, objectCreator());
            }
            
            if (locks[objectName].Item2.GetType() != typeof(T))

                throw new ArgumentException(String.Format("Unexpected safe object type {0} found for {1}.", locks[objectName].GetType().FullName, objectName), "objectName");

            if (readTimeout <= 0)

                throw new ArgumentException("Read timeout must be a positive integer.", "readTimeout");

            this.readTimeout = readTimeout;

            if (writeTimeout <= 0 && writeTimeout != NO_LOCK_TIMEOUT)

                throw new ArgumentException("Write timeout must be a positive integer.", "writeTimeout");

            this.writeTimeout = writeTimeout;

            this.tuple = locks[objectName];
        }

        /// <summary>
        /// Tries to add an object safely to the internal dictionary using a key and returns true 
        /// if the key does not exist in the dictionary; otherwise, if the key already exists, returns false.
        /// </summary>
        /// <param name="objectName">The key for the object.</param>
        /// <param name="safeObject">The object.</param>
        public static bool TryAdd(string objectName, T safeObject)
        {
            if (string.IsNullOrEmpty(objectName))

                throw new ArgumentException("Must specify object name.", "objectName");

            if (safeObject == null)

                throw new ArgumentException("Safe object cannot be null.", "safeObject");

            return locks.TryAdd(objectName, new Tuple<ReaderWriterLockSlim, object>(new ReaderWriterLockSlim(), safeObject));
        }

        /// <summary>
        /// Indicates that a read-lock is held for the object.
        /// </summary>
        public bool CanRead
        {
            get
            {
                if (this.tuple.Item1.IsReadLockHeld)

                    return true;

                else

                    return TryEnterReadLock();
            }
        }

        /// <summary>
        /// Indicates that a write-lock is held for the object.
        /// </summary>
        public bool CanWrite
        {
            get
            {
                if (this.tuple.Item1.IsWriteLockHeld)

                    return true;

                else

                    return TryEnterWriteLock();
            }
        }

        /// <summary>
        /// Provides access to the object.
        /// </summary>
        /// <remarks>
        /// Note this property should only be used appropriately within the scope of a read and/or write lock.
        /// </remarks>
        /// <seealso cref="CanRead"/>
        /// <seealso cref="CanWrite"/>
        public T Object
        {
            get
            {
                return (T)this.tuple.Item2;
            }
        }

        private bool TryEnterReadLock()
        {
            if (writeTimeout > NO_LOCK_TIMEOUT)
            {
                this.tuple.Item1.TryEnterUpgradeableReadLock(this.readTimeout);

                return this.tuple.Item1.IsUpgradeableReadLockHeld;
            }
            else
            {
                this.tuple.Item1.TryEnterReadLock(this.readTimeout);

                return this.tuple.Item1.IsReadLockHeld;
            }
        }

        private bool TryEnterWriteLock()
        {
            if (writeTimeout > NO_LOCK_TIMEOUT)
            {
                this.tuple.Item1.TryEnterWriteLock(this.writeTimeout);

                return this.tuple.Item1.IsWriteLockHeld;
            }

            return false;
        }

        /// <summary>
        /// The dispose method.
        /// </summary>
        public void Dispose()
        {
            if (this.tuple.Item1.IsWriteLockHeld)

                this.tuple.Item1.ExitWriteLock();

            if (this.tuple.Item1.IsUpgradeableReadLockHeld)

                this.tuple.Item1.ExitUpgradeableReadLock();

            else if (this.tuple.Item1.IsReadLockHeld)

                this.tuple.Item1.ExitReadLock();
        }
    }
}

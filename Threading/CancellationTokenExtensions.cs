using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace AllVerge.SystemPrimitives.Threading
{
    public static class CancellationTokenExtensions
    {
        private struct CancellationTokenRegistrationState
        {
            public CancellationTokenRegistration Regstration;
        }

        /// <summary>
        ///  Registers a delegate that will be called when this System.Threading.CancellationToken is canceled.  
        ///  The registration will be automatically unregistered when the <paramref name="callback"/> is invoked.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <param name="callback">The delegate to be executed when the System.Threading.CancellationToken is canceled.</param>
        public static void RegisterWithAutoUnregister(this CancellationToken cancellationToken, Action callback)
        {
            CancellationTokenRegistrationState registrationState = new CancellationTokenRegistrationState();

            Action<Object> unregisterAndCallback = (s) => { ((CancellationTokenRegistrationState)s).Regstration.Dispose(); callback(); };

            registrationState.Regstration = cancellationToken.Register(unregisterAndCallback, registrationState);
        }
    }
}

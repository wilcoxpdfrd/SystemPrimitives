using System;
using System.Threading;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Runtime
{
    public interface ICountdownTimer
    {
        TimeSpan OriginalTimeout { get; }

        TimeSpan ElapsedTime();
        CancellationToken GetCancellationToken();
        Task<CancellationToken> GetCancellationTokenAsync();
        TimeSpan RemainingTime();
    }
}
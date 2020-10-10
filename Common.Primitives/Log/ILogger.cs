using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public interface ILogger
    {
        Task LogDebugAsync(string message, CancellationToken cancellationToken);
        Task LogDebugAsync(string message, Exception ex, CancellationToken cancellationToken);
        Task LogInfoAsync(string message, CancellationToken cancellationToken);
        Task LogInfoAsync(string message, Exception ex, CancellationToken cancellationToken);
        Task LogWarningAsync(string message, CancellationToken cancellationToken);
        Task LogWarningAsync(string message, Exception ex, CancellationToken cancellationToken);
        Task LogErrorAsync(string message, CancellationToken cancellationToken);
        Task LogErrorAsync(string message, Exception ex, CancellationToken cancellationToken);
    }
}

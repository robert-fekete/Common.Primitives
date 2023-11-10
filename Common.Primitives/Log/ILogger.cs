using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public interface ILogger
    {
        // Sync logging
        void LogTrace(string message);
        void LogTrace(string message, Exception ex);
        void LogDebug(string message);
        void LogDebug(string message, Exception ex);
        void LogInfo(string message);
        void LogInfo(string message, Exception ex);
        void LogWarning(string message);
        void LogWarning(string message, Exception ex);
        void LogError(string message);
        void LogError(string message, Exception ex);

        // Async logging
        Task LogTraceAsync(string message, CancellationToken cancellationToken);
        Task LogTraceAsync(string message, Exception ex, CancellationToken cancellationToken);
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

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public interface IDispatchingLogger
    {
        // Sync logging
        void LogTrace(string message, string target);
        void LogTrace(string message, Exception ex, string target);
        void LogDebug(string message, string target);
        void LogDebug(string message, Exception ex, string target);
        void LogInfo(string message, string target);
        void LogInfo(string message, Exception ex, string target);
        void LogWarning(string message, string target);
        void LogWarning(string message, Exception ex, string target);
        void LogError(string message, string target);
        void LogError(string message, Exception ex, string target);

        // Async logging
        Task LogTraceAsync(string message, string target, CancellationToken cancellationToken);
        Task LogTraceAsync(string message, Exception ex, string target, CancellationToken cancellationToken);
        Task LogDebugAsync(string message, string target, CancellationToken cancellationToken);
        Task LogDebugAsync(string message, Exception ex, string target, CancellationToken cancellationToken);
        Task LogInfoAsync(string message, string target, CancellationToken cancellationToken);
        Task LogInfoAsync(string message, Exception ex, string target, CancellationToken cancellationToken);
        Task LogWarningAsync(string message, string target, CancellationToken cancellationToken);
        Task LogWarningAsync(string message, Exception ex, string target, CancellationToken cancellationToken);
        Task LogErrorAsync(string message, string target, CancellationToken cancellationToken);
        Task LogErrorAsync(string message, Exception ex, string target, CancellationToken cancellationToken);
    }
}

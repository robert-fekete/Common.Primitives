using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    internal interface ILogProvider
    {
        LogLevel MinimumLogLevel { get; }

        Task LogLineAsync(string line, CancellationToken cancellationToken);
    }
}

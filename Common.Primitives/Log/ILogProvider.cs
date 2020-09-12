using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public interface ILogProvider
    {
        Task LogLineAsync(string line, CancellationToken cancellationToken);
    }
}

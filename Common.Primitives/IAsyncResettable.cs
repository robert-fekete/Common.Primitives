using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives
{
    public interface IAsyncResettable
    {
        Task ResetAsync(CancellationToken cancellationToken);
    }
}

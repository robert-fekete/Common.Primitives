using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives
{
    public interface IAsyncValidatable
    {
        Task<(bool, string)> IsValidAsync(CancellationToken cancellationToken);
    }
}

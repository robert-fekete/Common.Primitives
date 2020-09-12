using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Initializable
{
    public interface IInitializable
    {
        Task InitAsync(CancellationToken cancellationToken);
    }
}

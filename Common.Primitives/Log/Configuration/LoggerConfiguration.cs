using System.Collections.Generic;
using System.Linq;

namespace Common.Primitives.Log.Configuration
{
    class LoggerConfiguration
    {
        public IEnumerable<ProviderConfiguration>? Providers { get; set; }

        public IEnumerable<ILogProvider> GetLogProviders() => Providers.Select(p => p.GetLogProvider());
    }
}

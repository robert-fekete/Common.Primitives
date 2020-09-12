using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public class ConsoleLogProvider : ILogProvider
    {
        public Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            Console.WriteLine(line);
            return Task.CompletedTask;
        }
    }
}

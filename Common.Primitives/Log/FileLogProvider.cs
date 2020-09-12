using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Primitives.Log
{
    public class FileLogProvider : ILogProvider
    {
        private readonly string filePath;

        public FileLogProvider(string filePath)
        {
            this.filePath = filePath;
        }

        public async Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            await File.AppendAllTextAsync(filePath, line, cancellationToken);
            await File.AppendAllTextAsync(filePath, Environment.NewLine, cancellationToken);
        }
    }
}

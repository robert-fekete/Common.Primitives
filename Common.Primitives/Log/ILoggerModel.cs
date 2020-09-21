using System.Collections.Generic;

namespace Common.Primitives.Log
{
    public interface ILoggerModel
    {
        string? FilePath { get; }
        List<string> LogMessages { get; }
    }
}
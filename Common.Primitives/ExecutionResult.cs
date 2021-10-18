namespace Common.Primitives
{
    public class ExecutionResult
    {
        public ExecutionResult(Status status, string? message)
        {
            Status = status;
            Message = message;
        }

        public Status Status { get; }
        public string? Message { get; }
    }

    public enum Status
    {
        Success,
        Warning,
        Error
    }
}

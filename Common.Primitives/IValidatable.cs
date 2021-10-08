namespace Common.Primitives
{
    public interface IValidatable
    {
        bool IsValid(out string message);
    }
}

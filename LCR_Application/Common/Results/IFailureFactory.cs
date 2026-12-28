namespace LCR_Application.Common.Results;

/// <summary>
/// Lets generic code build a failed result without knowing whether it is a <see cref="Result"/>
/// or a <see cref="Result{TValue}"/>. The validation behavior needs this, because one class
/// serves every request. A static abstract member keeps it checked by the compiler, with no reflection.
/// </summary>
/// <typeparam name="TSelf">The result type that implements the interface.</typeparam>
public interface IFailureFactory<TSelf>
    where TSelf : IFailureFactory<TSelf>
{
    /// <summary>Creates a failed result that carries <paramref name="error"/>.</summary>
    static abstract TSelf Failure(Error error);
}

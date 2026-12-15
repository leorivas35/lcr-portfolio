using LCR_Application.Common.Results;

namespace LCR_Application.Common.Messaging;

/// <summary>A request that reads state and never changes it.</summary>
public interface IQuery<TResponse>;

public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}

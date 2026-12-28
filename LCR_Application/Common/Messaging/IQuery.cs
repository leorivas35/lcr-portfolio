using LCR_Application.Common.Results;
using MediatR;

namespace LCR_Application.Common.Messaging;

/// <summary>A request that reads data and changes nothing. Its handler never uses the Unit of Work.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;

/// <summary>Handles a query.</summary>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;

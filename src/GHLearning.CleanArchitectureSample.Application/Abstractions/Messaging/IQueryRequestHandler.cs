using GHLearning.CleanArchitectureSample.SharedKernel;
using MediatR;

namespace GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

public interface IQueryRequestHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
	where TQuery : IQueryRequest<TResponse>;

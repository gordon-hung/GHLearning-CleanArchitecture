using GHLearning.CleanArchitectureSample.SharedKernel;
using MediatR;

namespace GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

public interface IQueryRequest<TResponse> : IRequest<Result<TResponse>>;

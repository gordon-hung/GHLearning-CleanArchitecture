using GHLearning.CleanArchitectureSample.SharedKernel;
using MediatR;

namespace GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

public interface ICommandRequest : IRequest<Result>, IBaseCommandRequest;

public interface ICommandRequest<TResponse> : IRequest<Result<TResponse>>, IBaseCommandRequest;

public interface IBaseCommandRequest;

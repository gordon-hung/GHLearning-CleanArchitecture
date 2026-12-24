using GHLearning.CleanArchitectureSample.SharedKernel;
using MediatR;

namespace GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

public interface ICommandRequestHandler<in TCommand>
	: IRequestHandler<TCommand, Result>
	where TCommand : ICommandRequest;

public interface ICommandRequestHandler<in TCommand, TResponse>
	: IRequestHandler<TCommand, Result<TResponse>>
	where TCommand : ICommandRequest<TResponse>;

using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.TodoItems.Delete;

public record TodoItemDeleteCommandRequest(
	Guid Id) : ICommandRequest;

using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.TodoItems.Completed;

public record TodoItemCompletedCommandRequest(
	Guid Id) : ICommandRequest;

using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.TodoItems.Get;

public record TodoItemGetQueryRequest(
	Guid Id) : IQueryRequest<TodoItemGetResponse>;

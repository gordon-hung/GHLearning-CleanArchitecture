using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.TodoItems.Query;

public sealed record TodoItemQueryRequest : IQueryRequest<IReadOnlyCollection<TodoItemQueryResponse>>;

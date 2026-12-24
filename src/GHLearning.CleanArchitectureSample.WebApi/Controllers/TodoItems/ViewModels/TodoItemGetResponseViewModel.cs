using GHLearning.CleanArchitectureSample.Core.TodoItems;

namespace GHLearning.CleanArchitectureSample.WebApi.Controllers.TodoItems.ViewModels;

public record TodoItemGetResponseViewModel(
	Guid Id,
	Guid UserId,
	string Description,
	DateTimeOffset? DueDate,
	IReadOnlyCollection<string> Labels,
	sbyte IsCompleted,
	DateTimeOffset CreatedAt,
	DateTimeOffset? CompletedAt,
	Priority Priority);

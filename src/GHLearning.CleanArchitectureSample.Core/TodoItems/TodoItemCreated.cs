using GHLearning.CleanArchitectureSample.Core.TodoItems;

namespace GHLearning.CleanArchitectureSample.Core.TodoItems;

public record TodoItemCreated(
	Guid Id,
	Guid UserId,
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	Priority Priority);

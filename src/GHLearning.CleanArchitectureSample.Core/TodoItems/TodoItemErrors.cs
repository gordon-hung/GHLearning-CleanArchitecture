using GHLearning.CleanArchitectureSample.SharedKernel;

namespace GHLearning.CleanArchitectureSample.Core.TodoItems;

public static class TodoItemErrors
{
	public static Error AlreadyCompleted(Guid todoItemId) => Error.Conflict(
		"TodoItems.AlreadyCompleted",
		$"The todo item with Id = '{todoItemId}' is already completed.");

	public static Error NotFound(Guid todoItemId) => Error.NotFound(
		"TodoItems.NotFound",
		$"The to-do item with the Id = '{todoItemId}' was not found");
}

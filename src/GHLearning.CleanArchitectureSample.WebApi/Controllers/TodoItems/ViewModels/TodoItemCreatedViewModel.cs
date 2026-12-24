using GHLearning.CleanArchitectureSample.Core.TodoItems;

namespace GHLearning.CleanArchitectureSample.WebApi.Controllers.TodoItems.ViewModels;

public record TodoItemCreatedViewModel(
	string Description,
	DateTimeOffset? DueDate,
	IEnumerable<string> Labels,
	Priority Priority);

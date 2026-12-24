using FluentValidation;

namespace GHLearning.CleanArchitectureSample.Application.TodoItems.Completed;

internal sealed class TodoItemCompletedCommandRequestValidator : AbstractValidator<TodoItemCompletedCommandRequest>
{
	public TodoItemCompletedCommandRequestValidator()
	{
		RuleFor(c => c.Id).NotEmpty();
	}
}

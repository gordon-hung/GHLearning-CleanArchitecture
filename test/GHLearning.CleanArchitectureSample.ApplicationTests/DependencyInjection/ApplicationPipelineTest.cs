using System.Diagnostics;
using FluentValidation;
using GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;
using GHLearning.CleanArchitectureSample.Application.Abstractions.Behaviors;
using GHLearning.CleanArchitectureSample.Application.TodoItems.Completed;
using GHLearning.CleanArchitectureSample.Application.TodoItems.Created;
using GHLearning.CleanArchitectureSample.Application.TodoItems.Delete;
using GHLearning.CleanArchitectureSample.Application.Users.Register;
using GHLearning.CleanArchitectureSample.Core.TodoItems;
using GHLearning.CleanArchitectureSample.Core.Users;
using GHLearning.CleanArchitectureSample.SharedKernel;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.CleanArchitectureSample.ApplicationTests.DependencyInjection;

/// <summary>
/// Sends requests through the registered MediatR pipeline with substitute repositories.
/// </summary>
public sealed class ApplicationPipelineTest : IDisposable
{
	private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
	private readonly ITodoItemRepository _todoItemRepository = Substitute.For<ITodoItemRepository>();
	private readonly ISequentialGuidGenerator _guidGenerator = Substitute.For<ISequentialGuidGenerator>();
	private readonly ActivitySource _activitySource = new($"{nameof(ApplicationPipelineTest)}.{Guid.NewGuid()}");
	private readonly ServiceProvider _provider;
	private readonly IMediator _mediator;

	public ApplicationPipelineTest()
	{
		_provider = new ServiceCollection()
			.AddLogging()
			.AddSingleton(_activitySource)
			.AddSingleton(_userRepository)
			.AddSingleton(_todoItemRepository)
			.AddSingleton(_guidGenerator)
			.AddSingleton(Substitute.For<IPasswordHasher>())
			.AddSingleton(Substitute.For<ITokenProvider>())
			.AddSingleton(Substitute.For<IUserContext>())
			.AddApplication()
			.BuildServiceProvider();
		_mediator = _provider.GetRequiredService<IMediator>();
	}

	public void Dispose()
	{
		_provider.Dispose();
		_activitySource.Dispose();
	}

	[Fact]
	public async Task Send_RunsTheHandlerInsideATracedActivity_WhenTheRequestIsValid()
	{
		var id = Guid.NewGuid();
		_guidGenerator.NewId().Returns(id);
		_userRepository.IsEmailUniqueAsync("user@example.test", Arg.Any<CancellationToken>()).Returns(true);
		var activities = new List<Activity>();
		using var listener = new ActivityListener
		{
			ShouldListenTo = source => source.Name == _activitySource.Name,
			Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
			ActivityStopped = activities.Add
		};
		ActivitySource.AddActivityListener(listener);

		var result = await _mediator.Send(new UserRegisterCommandRequest("user@example.test", "First", "Last", "password"));

		Assert.True(result.IsSuccess);
		Assert.Equal(id, result.Value);
		Assert.Equal(nameof(UserRegisterCommandRequest), Assert.Single(activities).GetTagItem("mediatr.request.name"));
	}

	[Fact]
	public async Task Send_ReturnsTheHandlerFailure()
	{
		_userRepository.IsEmailUniqueAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

		var result = await _mediator.Send(new UserRegisterCommandRequest("user@example.test", "First", "Last", "password"));

		Assert.Equal(UserErrors.EmailNotUnique, result.Error);
	}

	[Fact]
	public async Task Send_ReturnsEveryValidationError_ForAGenericResult()
	{
		var result = await _mediator.Send(new UserRegisterCommandRequest("not-an-email", "", "", "short"));

		Assert.True(result.IsFailure);
		var error = Assert.IsType<ValidationError>(result.Error);
		Assert.Equal(ErrorType.Validation, error.Type);
		Assert.Equal(4, error.Errors.Length);
		Assert.Empty(_userRepository.ReceivedCalls());
	}

	[Fact]
	public async Task Send_ReturnsAValidationError_ForAPlainResult()
	{
		var completed = await _mediator.Send(new TodoItemCompletedCommandRequest(Guid.Empty));
		var deleted = await _mediator.Send(new TodoItemDeleteCommandRequest(Guid.Empty));

		Assert.Single(Assert.IsType<ValidationError>(completed.Error).Errors);
		Assert.Single(Assert.IsType<ValidationError>(deleted.Error).Errors);
		Assert.Empty(_todoItemRepository.ReceivedCalls());
	}

	[Fact]
	public async Task Send_ValidatesTheTodoItem()
	{
		var result = await _mediator.Send(new TodoItemCreatedCommandRequest(
			Description: new string('x', 256),
			DueDate: DateTimeOffset.Now.AddDays(-2),
			Labels: [],
			Priority: (Priority)999));

		Assert.Equal(3, Assert.IsType<ValidationError>(result.Error).Errors.Length);
	}

	[Fact]
	public async Task Validation_Throws_WhenTheResponseIsNotAResult()
	{
		var validator = new InlineValidator<object>();
		validator.RuleFor(x => x).Must(_ => false).WithMessage("always invalid");
		var sut = new ValidationPipelineBehavior<object, string>([validator]);

		var exception = await Assert.ThrowsAsync<ValidationException>(
			() => sut.Handle(new object(), _ => Task.FromResult("unreachable"), CancellationToken.None));

		Assert.Equal("always invalid", Assert.Single(exception.Errors).ErrorMessage);
	}
}

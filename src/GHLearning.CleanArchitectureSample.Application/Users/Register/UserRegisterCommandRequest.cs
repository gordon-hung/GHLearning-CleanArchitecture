using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.Users.Register;

public sealed record UserRegisterCommandRequest(
	string Email,
	string FirstName,
	string LastName,
	string Password) : ICommandRequest<Guid>;

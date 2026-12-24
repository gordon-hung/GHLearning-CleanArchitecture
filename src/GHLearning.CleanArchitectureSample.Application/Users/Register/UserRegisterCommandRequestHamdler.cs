using GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;
using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;
using GHLearning.CleanArchitectureSample.Core.Users;
using GHLearning.CleanArchitectureSample.SharedKernel;

namespace GHLearning.CleanArchitectureSample.Application.Users.Register;

internal sealed class UserRegisterCommandRequestHamdler(
	IUserRepository userRepository,
	IPasswordHasher passwordHasher,
	ISequentialGuidGenerator sequentialGuidGenerator) : ICommandRequestHandler<UserRegisterCommandRequest, Guid>
{
	public async Task<Result<Guid>> Handle(UserRegisterCommandRequest command, CancellationToken cancellationToken)
	{
		if (!await userRepository.IsEmailUniqueAsync(command.Email, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<Guid>(UserErrors.EmailNotUnique);
		}

		var user = new UserCreated
		(
			Id: sequentialGuidGenerator.NewId(),
			Email: command.Email,
			FirstName: command.FirstName,
			LastName: command.LastName,
			PasswordHash: passwordHasher.Hash(command.Password)
		);

		await userRepository.CreatedAsync(user, cancellationToken).ConfigureAwait(false);

		return user.Id;
	}
}

using GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;
using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;
using GHLearning.CleanArchitectureSample.Core.Users;
using GHLearning.CleanArchitectureSample.SharedKernel;

namespace GHLearning.CleanArchitectureSample.Application.Users.Login;

internal sealed class LoginUserCommandHandler(
	IUserRepository userRepository,
	IPasswordHasher passwordHasher,
	ITokenProvider tokenProvider) : ICommandRequestHandler<UserLoginCommandRequest, string>
{
	public async Task<Result<string>> Handle(UserLoginCommandRequest command, CancellationToken cancellationToken)
	{
		var user = await userRepository.GetAsync(command.Email, cancellationToken).ConfigureAwait(false);

		if (user is null)
		{
			return Result.Failure<string>(UserErrors.NotFoundByEmail);
		}

		bool verified = passwordHasher.Verify(command.Password, user.PasswordHash);

		if (!verified)
		{
			return Result.Failure<string>(UserErrors.NotFoundByEmail);
		}

		string token = tokenProvider.Create(user);

		return token;
	}
}

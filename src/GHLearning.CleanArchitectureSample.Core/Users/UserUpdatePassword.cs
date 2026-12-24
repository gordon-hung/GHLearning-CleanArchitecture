namespace GHLearning.CleanArchitectureSample.Core.Users;

public record UserUpdatePassword(
	Guid Id,
	string Email,
	string PasswordHash);

namespace GHLearning.CleanArchitectureSample.WebApi.Controllers.Users.ViewModels;

public record UserGetResponseViewModel(
	Guid Id,
	string Email,
	string FirstName,
	string LastName);

namespace GHLearning.CleanArchitectureSample.WebApi.Controllers.Users.ViewModels;

public record UserRegisterViewModel(
	string Email,
	string FirstName,
	string LastName,
	string Password);

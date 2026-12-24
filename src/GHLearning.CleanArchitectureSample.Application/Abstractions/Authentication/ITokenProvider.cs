using GHLearning.CleanArchitectureSample.Core.Users;

namespace GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;

public interface ITokenProvider
{
	string Create(UserInfo user);
}

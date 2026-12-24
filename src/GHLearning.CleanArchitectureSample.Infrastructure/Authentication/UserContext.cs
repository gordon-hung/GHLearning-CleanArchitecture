using GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Http;

namespace GHLearning.CleanArchitectureSample.Infrastructure.Authentication;

internal sealed class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
	public Guid UserId => httpContextAccessor.HttpContext?.User.GetUserId()
		?? throw new ApplicationException("User context is unavailable");
}

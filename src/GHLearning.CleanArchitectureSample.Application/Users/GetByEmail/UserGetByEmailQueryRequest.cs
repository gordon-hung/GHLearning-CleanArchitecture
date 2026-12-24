using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.Users.GetByEmail;

public record UserGetByEmailQueryRequest(
	string Email) : IQueryRequest<UserGetByEmailQueryResponse>;

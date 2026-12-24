using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.Users.GetById;

public record UserGetByIdQueryRequest(
	Guid Id) : IQueryRequest<UserGetByIdQueryResponse>;

using GHLearning.CleanArchitectureSample.Application.Abstractions.Messaging;

namespace GHLearning.CleanArchitectureSample.Application.Users.Login;

public sealed record UserLoginCommandRequest(string Email, string Password) : ICommandRequest<string>;

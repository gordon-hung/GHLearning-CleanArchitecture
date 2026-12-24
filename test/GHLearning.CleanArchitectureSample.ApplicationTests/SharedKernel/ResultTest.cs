using GHLearning.CleanArchitectureSample.SharedKernel;

namespace GHLearning.CleanArchitectureSample.ApplicationTests.SharedKernel;

public class ResultTest
{
	private static readonly Error _Error = Error.NotFound("code", "description");

	public static TheoryData<Error, ErrorType> Errors => new()
	{
		{ Error.Validation("code", "description"), ErrorType.Validation },
		{ Error.Unauthorized("code", "description"), ErrorType.Unauthorized },
		{ Error.Forbidden("code", "description"), ErrorType.Forbidden },
		{ Error.NotFound("code", "description"), ErrorType.NotFound },
		{ Error.Conflict("code", "description"), ErrorType.Conflict },
		{ Error.InternalServerError("code", "description"), ErrorType.InternalServerError },
		{ Error.NotImplemented("code", "description"), ErrorType.NotImplemented },
	};

	[Theory]
	[MemberData(nameof(Errors))]
	public void Error_KeepsItsCodeDescriptionAndType(Error error, ErrorType type)
	{
		Assert.Equal("code", error.Code);
		Assert.Equal("description", error.Description);
		Assert.Equal(type, error.Type);
	}

	[Fact]
	public void Constructor_RejectsInconsistentStates()
	{
		Assert.Throws<ArgumentException>(() => new Result(true, _Error));
		Assert.Throws<ArgumentException>(() => new Result(false, Error.None));
	}

	[Fact]
	public void Value_IsOnlyAvailable_OnSuccess()
	{
		Assert.Equal("value", Result.Success("value").Value);
		Assert.Throws<InvalidOperationException>(() => Result.Failure<string>(_Error).Value);
	}

	[Fact]
	public void ImplicitConversion_TurnsNullIntoAFailure()
	{
		Result<string> success = "value";
		Result<string> failure = (string?)null;

		Assert.True(success.IsSuccess);
		Assert.Equal(Error.NullValue, failure.Error);
	}

	[Fact]
	public void ValidationError_CollectsOnlyTheFailures()
	{
		var error = ValidationError.FromResults([Result.Success(), Result.Failure(_Error)]);

		Assert.Equal([_Error], error.Errors);
	}
}

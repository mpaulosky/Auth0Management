using Domain.Abstractions;

using FluentAssertions;

namespace Domain.Tests.Unit.Abstractions;

public class ResultTests
{
	private static readonly ResultError _error = new("user.not_found", "User was not found.");

	[Fact]
	public void Success_HasNoError()
	{
		Result result = Result.Success();

		result.IsSuccess.Should().BeTrue();
		result.IsFailure.Should().BeFalse();
		result.Error.Should().BeNull();
	}

	[Fact]
	public void Failure_CarriesItsError()
	{
		Result result = Result.Failure(_error);

		result.IsSuccess.Should().BeFalse();
		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(_error);
	}

	[Fact]
	public void SuccessOfT_HasNoErrorAndExposesValue()
	{
		Result<int> result = Result.Success(42);

		result.IsSuccess.Should().BeTrue();
		result.Error.Should().BeNull();
		result.Value.Should().Be(42);
	}

	[Fact]
	public void FailureOfT_CarriesItsError()
	{
		Result<int> result = Result.Failure<int>(_error);

		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(_error);
	}

	[Fact]
	public void FailureOfT_ReadingValue_Throws()
	{
		Result<int> result = Result.Failure<int>(_error);

		Func<int> read = () => result.Value;

		read.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Failure_WithNullError_Throws()
	{
		Action create = () => Result.Failure(null!);

		create.Should().Throw<ArgumentNullException>();
	}

	[Fact]
	public void FailureOfT_WithNullError_Throws()
	{
		Action create = () => Result.Failure<int>(null!);

		create.Should().Throw<ArgumentNullException>();
	}
}

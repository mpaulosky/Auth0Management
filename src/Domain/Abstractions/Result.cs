using System.Diagnostics.CodeAnalysis;

namespace Domain.Abstractions;

/// <summary>
/// The outcome of an operation that can fail in an expected way.
/// </summary>
public class Result
{
	protected Result(ResultError? error)
	{
		Error = error;
	}

	/// <summary>The failure reason, or <see langword="null" /> when the operation succeeded.</summary>
	public ResultError? Error { get; }

	[MemberNotNullWhen(false, nameof(Error))]
	public bool IsSuccess => Error is null;

	[MemberNotNullWhen(true, nameof(Error))]
	public bool IsFailure => Error is not null;

	public static Result Success()
	{
		return new Result(null);
	}

	public static Result Failure(ResultError error)
	{
		ArgumentNullException.ThrowIfNull(error);
		return new Result(error);
	}

	public static Result<T> Success<T>(T value)
	{
		return new Result<T>(value, null);
	}

	public static Result<T> Failure<T>(ResultError error)
	{
		ArgumentNullException.ThrowIfNull(error);
		return new Result<T>(default, error);
	}
}

/// <summary>
/// The outcome of an operation that returns a <typeparamref name="T" /> on success.
/// </summary>
public sealed class Result<T> : Result
{
	private readonly T? _value;

	internal Result(T? value, ResultError? error) : base(error)
	{
		_value = value;
	}

	/// <summary>The value of a successful result.</summary>
	/// <exception cref="InvalidOperationException">The result is a failure.</exception>
	public T Value => IsSuccess
		? _value!
		: throw new InvalidOperationException($"Cannot read the value of a failed result: {Error.Code}.");
}

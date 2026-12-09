namespace Domain.Abstractions;

/// <summary>
/// Describes why an operation failed: a stable machine-readable code and a human-readable message.
/// </summary>
public sealed record ResultError(string Code, string Message);

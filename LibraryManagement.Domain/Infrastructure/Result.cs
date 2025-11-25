namespace LibraryManagement.Domain.Infrastructure;

/// <summary>
/// Represents the result of an operation with validation messages
/// </summary>
public sealed class Result
{
    private readonly List<ValidationMessage> _messages = [];

    private Result(bool isValid, IEnumerable<ValidationMessage> messages)
    {
        IsValid = isValid;
        _messages.AddRange(messages);
    }

    public bool IsValid { get; }
    public IReadOnlyList<ValidationMessage> Messages => _messages.AsReadOnly();

    public static Result OK => new(true, []);

    public static Result WithMessages(params ValidationMessage[] messages)
        => new(messages.All(m => m.Severity != Severity.Error), messages);

    public static Result<T> For<T>(T value) => Result<T>.Success(value);

    public static Result<T> WithMessages<T>(params ValidationMessage[] messages)
        => Result<T>.Failure(messages);
}

public sealed class Result<T>
{
    private readonly T? _value;
    private readonly List<ValidationMessage> _messages = [];

    private Result(T? value, bool isValid, IEnumerable<ValidationMessage> messages)
    {
        _value = value;
        IsValid = isValid;
        _messages.AddRange(messages);
    }

    public bool IsValid { get; }
    public T Value => IsValid ? _value! : throw new InvalidOperationException("Cannot access value of failed result");
    public IReadOnlyList<ValidationMessage> Messages => _messages.AsReadOnly();

    internal static Result<T> Success(T value) => new(value, true, []);
    internal static Result<T> Failure(IEnumerable<ValidationMessage> messages)
        => new(default, false, messages);

    /// <summary>
    /// Chain operations that return Result
    /// </summary>
    public Result<TNext> Act<TNext>(Func<T, Result<TNext>> next)
    {
        if (!IsValid)
        {
            return Result<TNext>.Failure(_messages);
        }

        var result = next(_value!);
        return result.IsValid
            ? result
            : Result<TNext>.Failure(_messages.Concat(result.Messages));
    }

    /// <summary>
    /// Chain operations without changing the value
    /// </summary>
    public Result<T> Act(Func<T, Result> next)
    {
        if (!IsValid)
        {
            return this;
        }

        var result = next(_value!);
        return result.IsValid
            ? this
            : Result<T>.Failure(_messages.Concat(result.Messages));
    }
}

public enum Severity { Info, Warning, Error }

public sealed record ValidationMessage(Severity Severity, string Message)
{
    public static ValidationMessage Error(string message) => new(Severity.Error, message);
    public static ValidationMessage Warning(string message) => new(Severity.Warning, message);
    public static ValidationMessage Info(string message) => new(Severity.Info, message);
}
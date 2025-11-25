using LibraryManagement.Domain.Infrastructure;

namespace LibraryManagement.Domain;

public sealed record BookId
{
    private BookId(Guid value) => Value = value;

    public Guid Value { get; }

    public static BookId Next() => new(Guid.NewGuid());
    public static BookId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

public sealed record MemberId
{
    private MemberId(Guid value) => Value = value;

    public Guid Value { get; }

    public static MemberId Next() => new(Guid.NewGuid());
    public static MemberId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}

public sealed record ISBN
{
    private ISBN(string value) => Value = value;

    public string Value { get; }

    public static Result<ISBN> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result.WithMessages<ISBN>(ValidationMessage.Error("ISBN is required"));

        // Simple validation - ISBN should be 10 or 13 digits
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.Length != 10 && digits.Length != 13)
            return Result.WithMessages<ISBN>(ValidationMessage.Error("ISBN must be 10 or 13 digits"));

        return Result.For(new ISBN(digits));
    }

    public override string ToString() => Value;
}

public enum BookStatus
{
    Available,
    Borrowed,
    Reserved
}
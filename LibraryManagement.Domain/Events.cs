namespace LibraryManagement.Domain;

public abstract record BookEvent
{
    public required BookId BookId { get; init; }
}

public sealed record BookRegistered : BookEvent
{
    public required ISBN Isbn { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
}

public sealed record BookBorrowed : BookEvent
{
    public required MemberId BorrowedBy { get; init; }
    public required DateOnly BorrowDate { get; init; }
    public required DateOnly DueDate { get; init; }
}

public sealed record BookReturned : BookEvent
{
    public required MemberId ReturnedBy { get; init; }
    public required DateOnly ReturnDate { get; init; }
}

// TODO: Add BookReserved event for the new feature
public sealed record BookReserved : BookEvent
{
    public required MemberId ReservedBy {get; init; }
}
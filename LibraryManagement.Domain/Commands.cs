namespace LibraryManagement.Domain;

public abstract record BookCommand
{
    public required BookId BookId { get; init; }
}

public sealed record RegisterBook : BookCommand
{
    public required ISBN Isbn { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
}

public sealed record BorrowBook : BookCommand
{
    public required MemberId MemberId { get; init; }
    public required DateOnly DueDate { get; init; }
}

public sealed record ReturnBook : BookCommand
{
    public required MemberId MemberId { get; init; }
}

// TODO: Add ReserveBook command for the new feature
public sealed record ReserveBook : BookCommand
{
    public required MemberId MemberId { get; init; }
}
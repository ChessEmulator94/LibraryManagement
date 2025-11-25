namespace LibraryManagement.Domain;

using LibraryManagement.Domain.Infrastructure;

public sealed class Book : EventSourced<Book, BookId>
{
    private BookStatus _status = BookStatus.Available;
    private MemberId? _borrowedBy;
    private MemberId? _reservedBy;
    private ISBN _isbn = null!;
    private string _title = string.Empty;
    private string _author = string.Empty;

    public Book() : base(BookId.Next())
    {
    }

    public Book(BookId id) : base(id)
    {
    }

    // ==========================================
    // TODO 1: IMPLEMENT DECISION METHODS (20 min)
    // ==========================================

    public Result<Book> Decide(RegisterBook command)
    {
        // TODO: Implement book registration
        // - Apply BookRegistered event
        // Hint: Use ApplyEvent method and return Result<Book>
        throw new NotImplementedException();
    }

    public Result<Book> Decide(BorrowBook command)
    {
        // TODO: Implement borrowing logic with validation
        // Business Rules:
        // - Book must be Available (not Borrowed or Reserved)
        // - DueDate must be in the future
        // - Apply BookBorrowed event if valid
        // Hint: Use Result.WithMessages<Book>(...) for errors
        throw new NotImplementedException();
    }

    public Result<Book> Decide(ReturnBook command)
    {
        // TODO: Implement return logic with validation
        // Business Rules:
        // - Book must be Borrowed
        // - Only the person who borrowed can return it
        // - Apply BookReturned event if valid
        throw new NotImplementedException();
    }

    // ==========================================
    // TODO 2: IMPLEMENT EVENT HANDLERS
    // ==========================================

    internal void When(BookRegistered @event)
    {
        // TODO: Update aggregate state when book is registered
        // Set: _isbn, _title, _author, _status
        throw new NotImplementedException();
    }

    internal void When(BookBorrowed @event)
    {
        // TODO: Update aggregate state when book is borrowed
        // Set: _status, _borrowedBy
        throw new NotImplementedException();
    }

    internal void When(BookReturned @event)
    {
        // TODO: Update aggregate state when book is returned
        // Set: _status, _borrowedBy (clear it)
        throw new NotImplementedException();
    }

    // ==========================================
    // TODO 3: NEW FEATURE - RESERVE BOOK
    // ==========================================

    // TODO: Add Decide method for ReserveBook command
    // Business Rules:
    // - Book must be Available (not already Reserved or Borrowed)
    // - Apply BookReserved event

    // TODO: Add When method for BookReserved event
    // Set: _status = BookStatus.Reserved, _reservedBy
}
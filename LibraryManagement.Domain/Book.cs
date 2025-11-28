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
        // Register a new book by applying the BookRegistered event
        // The ApplyEvent method will:
        // 1. Call the When(BookRegistered) handler to update state
        // 2. Add the event to uncommitted events
        // 3. Return Result<Book> containing this aggregate
        return ApplyEvent(new BookRegistered
        {
            BookId = command.BookId,
            Isbn = command.Isbn,
            Title = command.Title,
            Author = command.Author
        });
    }

    public Result<Book> Decide(BorrowBook command)
    {
        // TODO: Implement borrowing logic with validation
        // Business Rules:
        // - Book must be Available (not Borrowed or Reserved)d
        // - DueDate must be in the future
        // - Apply BookBorrowed event if valid
        // Hint: Use Result.WithMessages<Book>(...) for errors
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);

        if (_status != BookStatus.Available)
        {
            return Result.WithMessages<Book>(ValidationMessage.Error("Book is not available"));    
        }
        if (!(command.DueDate > today))
        {
            return Result.WithMessages<Book>(ValidationMessage.Error("Due date is not in the future"));
        }

        return ApplyEvent(new BookBorrowed
        {
            BookId = command.BookId,
            BorrowedBy = command.MemberId,
            BorrowDate = today,
            DueDate = command.DueDate,
        });
    }

    public Result<Book> Decide(ReturnBook command)
    {
        // TODO: Implement return logic with validation
        // Business Rules:
        // - Book must be Borrowed
        // - Only the person who borrowed can return it
        // - Apply BookReturned event if valid
        if (_status != BookStatus.Borrowed)
        {
            return Result.WithMessages<Book>(ValidationMessage.Error("Book is not already borrowed"));
        } 
        if (_borrowedBy != command.MemberId)
        {
            return Result.WithMessages<Book>(ValidationMessage.Error("Book may only be returned by initial borrowing party"));
        }
        
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);

        return ApplyEvent(new BookReturned
        {
            BookId = command.BookId,
            ReturnedBy = command.MemberId,
            ReturnDate = today
        });
    }

    public Result<Book> Decide(ReserveBook command)
    {
        // TODO: Add Decide method for ReserveBook command
        // Business Rules:
        // - Book must be Available (not already Reserved or Borrowed)
        // - Apply BookReserved event
        if (_status != BookStatus.Available)
        {
            return Result.WithMessages<Book>(ValidationMessage.Error("Book is not available"));
        } 

        return ApplyEvent(new BookReserved
        {
            BookId = command.BookId,
            ReservedBy = command.MemberId
        });
    }

    // ==========================================
    // TODO 2: IMPLEMENT EVENT HANDLERS
    // ==========================================

    public void When(BookRegistered @event)
    {
        // Update the aggregate state based on the event
        // This is called by the EventSourced base class after an event is applied
        _isbn = @event.Isbn;
        _title = @event.Title;
        _author = @event.Author;
        _status = BookStatus.Available;
    }

    public void When(BookBorrowed @event)
    {
        // TODO: Update aggregate state when book is borrowed
        // Set: _status, _borrowedBy
        _status = BookStatus.Borrowed;
        _borrowedBy = @event.BorrowedBy;
    }

    public void When(BookReturned @event)
    {
        // TODO: Update aggregate state when book is returned
        // Set: _status, _borrowedBy (clear it)
        _status = BookStatus.Available;
        _borrowedBy = null;
    }

    public void When(BookReserved @event)
    {
        // TODO: Add When method for BookReserved event
        // Set: _status = BookStatus.Reserved, _reservedBy
        _status = BookStatus.Reserved;
        _reservedBy = @event.ReservedBy;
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
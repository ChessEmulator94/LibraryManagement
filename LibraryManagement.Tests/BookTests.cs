namespace LibraryManagement.Tests;

using LibraryManagement.Domain;
using LibraryManagement.Domain.Infrastructure;

public class BookTests
{
    [Fact]
    public void RegisterBook_ShouldSucceed_WhenValidData()
    {
        // Arrange
        var book = new Book();
        var isbn = ISBN.Create("1234567890").Value;
        var command = new RegisterBook
        {
            BookId = book.Id,
            Isbn = isbn,
            Title = "Clean Code",
            Author = "Robert C. Martin"
        };

        // Act
        var result = book.Decide(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Single(book.UncommittedEvents);
        Assert.IsType<BookRegistered>(book.UncommittedEvents.First());
    }

    [Fact]
    public void BorrowBook_ShouldSucceed_WhenBookIsAvailable()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var command = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        };

        // Act
        var result = book.Decide(command);

        // Assert
        Assert.True(result.IsValid);
        // TODO: Add more assertions
        Assert.Single(book.UncommittedEvents);
        Assert.IsType<BookBorrowed>(book.UncommittedEvents.First());
    }

    // TODO: Add test for BorrowBook_ShouldFail_WhenBookIsAlreadyBorrowed
    [Fact]
    public void BorrowBook_ShouldFail_WhenBookIsAlreadyBorrowed()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var command = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        };

        // Act
        var firstResult = book.Decide(command);
        var secondResult = book.Decide(command);

        // Assert
        // TODO: Add more assertions
        Assert.True(firstResult.IsValid);
        Assert.False(secondResult.IsValid);
        Assert.Equal("Book is not available",secondResult.Messages[0].Message);
    }

        [Fact]
    public void BorrowBook_ShouldFail_WhenDueDateIsNotInFuture()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var command = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today)
        };

        // Act
        var firstResult = book.Decide(command);

        // Assert
        Assert.False(firstResult.IsValid);
        Assert.Equal("Due date is not in the future",firstResult.Messages[0].Message);
    }

    // TODO: Add test for ReturnBook_ShouldSucceed_WhenBorrowedByCorrectMember
    [Fact]
    public void ReturnBook_ShouldSucceed_WhenBorrowedByCorrectMember()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var borrowCommand = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        };
        var returnCommand = new ReturnBook
        {
            BookId = book.Id,
            MemberId = memberId
        };

        // Act
        var resultBorrow = book.Decide(borrowCommand);
        var resultReturn = book.Decide(returnCommand);

        // Assert
        Assert.True(resultReturn.IsValid);
        Assert.IsType<BookReturned>(book.UncommittedEvents.Last());
    }

    // TODO: Add test for ReturnBook_ShouldFail_WhenReturnedByWrongMember
    [Fact]
    public void ReturnBook_ShouldFail_WhenReturnedByWrongMember()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var borrowCommand = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        };
        
        var wrongMember = MemberId.Next();
        var returnCommand = new ReturnBook
        {
            BookId = book.Id,
            MemberId = wrongMember
        };

        // Act
        var resultBorrow = book.Decide(borrowCommand);
        var resultReturn = book.Decide(returnCommand);

        // Assert
        Assert.False(resultReturn.IsValid);
        Assert.IsType<ValidationMessage>(resultReturn.Messages[0]);
        Assert.Equal("Book may only be returned by initial borrowing party",resultReturn.Messages[0].Message);
    }

    [Fact]
    public void ReturnBook_ShouldFail_WhenBookIsNotAlreadyBorrowed()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();

        var returnCommand = new ReturnBook
        {
            BookId = book.Id,
            MemberId = memberId
        };

        // Act
        var resultReturn = book.Decide(returnCommand);

        // Assert
        Assert.False(resultReturn.IsValid);
        Assert.IsType<ValidationMessage>(resultReturn.Messages[0]);
        Assert.Equal("Book is not already borrowed",resultReturn.Messages[0].Message);
    }

    // TODO: Add test for ReserveBook_ShouldSucceed_WhenBookIsAvailable
    [Fact]
    public void ReserveBook_ShouldSucceed_WhenBookIsAvailable()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();

        var reserveCommand = new ReserveBook
        {
            BookId = book.Id,
            MemberId = memberId
        };

        // Act
        var resultReserve = book.Decide(reserveCommand);

        // Assert    
        Assert.True(resultReserve.IsValid);
        Assert.IsType<BookReserved>(book.UncommittedEvents.Last());
    }
    
    [Fact]
    public void ReserveBook_ShouldFail_WhenBookIsNotAvailable()
    {
        // Arrange
        var book = CreateRegisteredBook();
        var memberId = MemberId.Next();
        var borrowCommand = new BorrowBook
        {
            BookId = book.Id,
            MemberId = memberId,
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14))
        };
        var reserveCommand = new ReserveBook
        {
            BookId = book.Id,
            MemberId = memberId
        };

        // Act
        var resultBorrow = book.Decide(borrowCommand);
        var resultReserve = book.Decide(reserveCommand);

        // Assert    
        Assert.False(resultReserve.IsValid);
        Assert.IsType<ValidationMessage>(resultReserve.Messages[0]);
        Assert.Equal("Book is not available",resultReserve.Messages[0].Message);
    }


    private static Book CreateRegisteredBook()
    {
        var book = new Book();
        var isbn = ISBN.Create("1234567890").Value;
        book.Decide(new RegisterBook
        {
            BookId = book.Id,
            Isbn = isbn,
            Title = "Test Book",
            Author = "Test Author"
        });
        book.MarkEventsAsCommitted();
        return book;
    }
}
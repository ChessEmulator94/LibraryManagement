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
        Assert.True(!secondResult.IsValid);
        Assert.Equal("Book is not available",secondResult.Messages[0].Message);
    }

    // TODO: Add test for ReturnBook_ShouldSucceed_WhenBorrowedByCorrectMember

    // TODO: Add test for ReturnBook_ShouldFail_WhenReturnedByWrongMember

    // TODO: Add test for ReserveBook_ShouldSucceed_WhenBookIsAvailable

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
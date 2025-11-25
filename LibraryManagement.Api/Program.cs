using LibraryManagement.Domain;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddScoped<BookCommandHandler>();

var app = builder.Build();

// Minimal API endpoints
var books = app.MapGroup("/api/books");

books.MapPost("/register", async (
    RegisterBookRequest request,
    BookCommandHandler handler) =>
{
    var isbnResult = ISBN.Create(request.Isbn);
    if (!isbnResult.IsValid)
        return Results.BadRequest(isbnResult.Messages);

    var command = new RegisterBook
    {
        BookId = BookId.Next(),
        Isbn = isbnResult.Value,
        Title = request.Title,
        Author = request.Author
    };

    var result = await handler.Handle(command);
    return result.IsValid
        ? Results.Ok(new { command.BookId })
        : Results.BadRequest(result.Messages);
});

books.MapPost("/{id}/borrow", async (
    Guid id,
    BorrowBookRequest request,
    BookCommandHandler handler) =>
{
    var command = new BorrowBook
    {
        BookId = BookId.From(id),
        MemberId = MemberId.From(request.MemberId),
        DueDate = request.DueDate
    };

    var result = await handler.Handle(command);
    return result.IsValid
        ? Results.Ok()
        : Results.BadRequest(result.Messages);
});

books.MapPost("/{id}/return", async (
    Guid id,
    ReturnBookRequest request,
    BookCommandHandler handler) =>
{
    var command = new ReturnBook
    {
        BookId = BookId.From(id),
        MemberId = MemberId.From(request.MemberId)
    };

    var result = await handler.Handle(command);
    return result.IsValid
        ? Results.Ok()
        : Results.BadRequest(result.Messages);
});

app.Run();

// Request DTOs
record RegisterBookRequest(string Isbn, string Title, string Author);
record BorrowBookRequest(Guid MemberId, DateOnly DueDate);
record ReturnBookRequest(Guid MemberId);
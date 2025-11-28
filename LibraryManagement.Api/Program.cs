using LibraryManagement.Domain;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddScoped<BookCommandHandler>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() 
    { 
        Title = "Library Management API", 
        Version = "v1",
        Description = "A simple library management system demonstrating event sourcing and domain-driven design"
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library Management API v1");
    options.RoutePrefix = string.Empty;
});

var books = app.MapGroup("/api/books")
    .WithTags("Books");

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
})
.WithName("RegisterBook")
.WithDescription("Register a new book in the library system")
.Produces(200)
.Produces(400);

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
})
.WithName("BorrowBook")
.WithDescription("Borrow a book from the library")
.Produces(200)
.Produces(400);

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
})
.WithName("ReturnBook")
.WithDescription("Return a borrowed book to the library")
.Produces(200)
.Produces(400);

books.MapPost("/{id}/reserve", async (
    Guid id,
    ReserveBookRequest request,
    BookCommandHandler handler) =>
{
    var command = new ReserveBook
    {
        BookId = BookId.From(id),
        MemberId = MemberId.From(request.MemberId)
    };

    var result = await handler.Handle(command);
    return result.IsValid
        ? Results.Ok()
        : Results.BadRequest(result.Messages);
})
.WithName("ReserveBook")
.WithDescription("Reserve a book from the library")
.Produces(200)
.Produces(400);

app.Run();

// Request DTOs
record RegisterBookRequest(string Isbn, string Title, string Author);
record BorrowBookRequest(Guid MemberId, DateOnly DueDate);
record ReturnBookRequest(Guid MemberId);
record ReserveBookRequest(Guid MemberId);
namespace LibraryManagement.Domain;

using LibraryManagement.Domain.Infrastructure;

public sealed class BookCommandHandler :
    ICommandHandler<RegisterBook>,
    ICommandHandler<BorrowBook>,
    ICommandHandler<ReturnBook>,
    ICommandHandler<ReserveBook>

{
    private readonly IBookRepository _repository;

    public BookCommandHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(RegisterBook command)
    {
        var book = new Book(command.BookId);
        var result = book.Decide(command);

        if (!result.IsValid)
            return Result.WithMessages([.. result.Messages]);

        await _repository.Save(result.Value);
        return Result.OK;
    }

    public async Task<Result> Handle(BorrowBook command)
    {
        var book = await _repository.GetById(command.BookId);
        if (book is null)
            return Result.WithMessages(ValidationMessage.Error("Book not found"));

        var result = book.Decide(command);

        if (!result.IsValid)
            return Result.WithMessages([.. result.Messages]);

        await _repository.Save(result.Value);
        return Result.OK;
    }

    public async Task<Result> Handle(ReturnBook command)
    {
        var book = await _repository.GetById(command.BookId);
        if (book is null)
            return Result.WithMessages(ValidationMessage.Error("Book not found"));

        var result = book.Decide(command);

        if (!result.IsValid)
            return Result.WithMessages([.. result.Messages]);

        await _repository.Save(result.Value);
        return Result.OK;
    }

    public async Task<Result> Handle(ReserveBook command)
    {
        var book = await _repository.GetById(command.BookId);
        if (book is null)
            return Result.WithMessages(ValidationMessage.Error("Book not found"));

        var result = book.Decide(command);

        if (!result.IsValid)
            return Result.WithMessages([.. result.Messages]);

        await _repository.Save(result.Value);
        return Result.OK;
    }
}
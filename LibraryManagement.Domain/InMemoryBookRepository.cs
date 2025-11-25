namespace LibraryManagement.Domain;

using System.Collections.Concurrent;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<BookId, List<object>> _eventStore = new();

    public Task<Book?> GetById(BookId id)
    {
        if (!_eventStore.TryGetValue(id, out var events))
            return Task.FromResult<Book?>(null);

        var book = new Book(id);
        book.LoadFromHistory(events);
        return Task.FromResult<Book?>(book);
    }

    public Task Save(Book book)
    {
        var events = book.UncommittedEvents.ToList();

        _eventStore.AddOrUpdate(
            book.Id,
            _ => events,
            (_, existing) =>
            {
                existing.AddRange(events);
                return existing;
            });

        book.MarkEventsAsCommitted();
        return Task.CompletedTask;
    }
}
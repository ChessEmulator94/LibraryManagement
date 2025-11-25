namespace LibraryManagement.Domain;

public interface IBookRepository
{
    Task<Book?> GetById(BookId id);
    Task Save(Book book);
}
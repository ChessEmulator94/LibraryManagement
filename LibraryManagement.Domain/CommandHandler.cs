using LibraryManagement.Domain.Infrastructure;

namespace LibraryManagement.Domain;

public interface ICommandHandler<in TCommand>
{
    Task<Result> Handle(TCommand command);
}
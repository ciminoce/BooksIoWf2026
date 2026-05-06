using BooksIoWf2026.Data.Interfaces;

namespace BooksIoWf2026.Data
{
    public interface IUnitOfWork
    {
        IAuthorRepository Authors { get; }
        IPublisherRepository Publishers { get; }
        IBookRepository Books { get; }
        void Save();
    }
}

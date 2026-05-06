using BooksIoWf2026.Entities;

namespace BooksIoWf2026.Data.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        bool ExistSameName(string title, int? bookId = null);
    }
}

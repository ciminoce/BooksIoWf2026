using BooksIoWf2026.Entities;

namespace BooksIoWf2026.Data.Interfaces
{
    public interface IAuthorRepository : IRepository<Author>
    {
        bool ExistSameName(string FirstName, string LastName, int? authorId = null);
        bool HasBooks(int id);

    }
}

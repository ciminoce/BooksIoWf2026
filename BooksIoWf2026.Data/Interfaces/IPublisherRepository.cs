using BooksIoWf2026.Entities;

namespace BooksIoWf2026.Data.Interfaces
{
    public interface IPublisherRepository : IRepository<Publisher>
    {
        bool ExistSameName(string name, int? publisherId = null);
        bool HasBooks(int id);
    }
}

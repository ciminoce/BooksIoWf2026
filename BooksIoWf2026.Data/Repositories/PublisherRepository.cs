using BooksIoWf2026.Data.Interfaces;
using BooksIoWf2026.Entities;

namespace BooksIoWf2026.Data.Repositories
{
    public class PublisherRepository : Repository<Publisher>, IPublisherRepository
    {
        public PublisherRepository(BooksDbContext context) : base(context)
        {
        }

        public bool ExistSameName(string name, int? publisherId = null)
        {
            return _context.Publishers.Any(p =>
                p.Name == name &&
                (publisherId == null || p.PublisherId != publisherId));
        }

        public bool HasBooks(int id)
        {
            return _context.Books.Any(b => b.PublisherId == id);
        }

    }
}

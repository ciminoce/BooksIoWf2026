using BooksIoWf2026.Data.Interfaces;
using BooksIoWf2026.Entities;

namespace BooksIoWf2026.Data.Repositories
{
    public class AuthorRepository : Repository<Author>, IAuthorRepository
    {
        public AuthorRepository(BooksDbContext context) : base(context)
        {
        }

        public bool ExistSameName(string firstName, string lastName, int? authorId = null)
        {
            return _context.Authors.Any(
                a => a.FirstName.ToLower() == firstName.ToLower()
                && a.LastName.ToLower() == lastName.ToLower() &&
                 a.AuthorId != authorId);
        }
        public bool HasBooks(int id)
        {
            return _context.Books.Any(b => b.AuthorId == id);
        }

    }
}

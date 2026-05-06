using BooksIoWf2026.Data;
using BooksIoWf2026.Data.Interfaces;
using BooksIoWf2026.Data.Repositories;
using BooksIoWf2026.Entities;
using Microsoft.EntityFrameworkCore;

namespace BooksIo2026.Data.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(BooksDbContext context) : base(context)
        {
        }

        public bool ExistSameName(string title, int? bookId = null)
        {
            return _context.Books.Any(b => b.Title == title && b.BookId != bookId);
        }

        public override List<Book> GetAll()
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .AsNoTracking().ToList();

        }
        public override Book? GetById(int id)
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .FirstOrDefault(b => b.BookId == id);

        }
    }
}

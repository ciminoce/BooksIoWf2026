using BooksIoWf2026.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BooksIoWf2026.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly BooksDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public Repository(BooksDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public virtual List<T> GetAll()
        {
            return _dbSet
                .AsNoTracking()
                .ToList();
        }

        public virtual T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }
    }
}

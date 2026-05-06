namespace BooksIoWf2026.Data.Interfaces
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        IQueryable<T> Query();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}

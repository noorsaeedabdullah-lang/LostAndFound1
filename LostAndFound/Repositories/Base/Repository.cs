
using LostAndFound.Data;
using Microsoft.EntityFrameworkCore;

namespace LostAndFound.Repositories.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _dbContext;

        private readonly DbSet<T> _dbset;

        public Repository(AppDbContext db)
        {
            _dbContext = db;
            _dbset = db.Set<T>();
        }

        public void Add(T obj)
        {
            _dbset.Add(obj);
            Save();
        }

        public void Delete(T obj)
        {
            _dbset.Remove(obj);
            Save();
        }

        public IEnumerable<T> GetAll()
        {
            return _dbset.ToList();
        }

        public T? GetById(int id)
        {
            return _dbset.Find(id);
        }

        public void Update(T obj)
        {
            _dbset.Update(obj);
            Save();
        }

        private void Save()
        {
            _dbContext.SaveChanges();
        }
    }
}


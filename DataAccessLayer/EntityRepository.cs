using Model;
using System.Collections.Generic;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T>
        where T : class, IDomainObject
    {
        private readonly FilmDbContext _filmDbContext;

        public EntityRepository()
        {
            _filmDbContext = new FilmDbContext();
        }

        public T GetFilm(int id)
        {
            return _filmDbContext.Set<T>().Find(id);
        }

        public IEnumerable<T> GetList()
        {
            return _filmDbContext.Set<T>();
        }

        public void Create(T obj)
        {
            _filmDbContext.Set<T>().Add(obj);
            _filmDbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            T entity = _filmDbContext.Set<T>().Find(id);
            if (entity != null)
            {
                _filmDbContext.Set<T>().Remove(entity);
                _filmDbContext.SaveChanges();
            }
        }

        public void Update(T obj)
        {
            var updating = _filmDbContext.Set<T>().Find(obj.Id);
            if (updating != null)
            {
                _filmDbContext.Entry(updating).CurrentValues.SetValues(obj);
                _filmDbContext.SaveChanges();
            }
        }
    }
}

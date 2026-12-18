using Model;
using System.Collections.Generic;

namespace DataAccessLayer
{
    public interface IRepository<T>
        where T : class, IDomainObject
    {
        IEnumerable<T> GetList();
        T GetFilm(int id);
        void Create(T item);
        void Update(T item);
        void Delete(int id);
    }
}
using DataAccessLayer;
using Model;
using System;

namespace BusinessLogical
{

    public class FilmCrudService : IFilmCrudService
    {
        public IRepository<Film> _repository;
        

        public FilmCrudService(IRepository<Film> repository)
        {
            _repository = repository;
            
        }

        public void AddFilm(int id, string title, string description, double duration, double grade)
        {
            Film film = new Film
            {
                Id = Math.Abs(id),
                Title = title,
                Description = description,
                Duration = duration,
                Grade = grade
            };
            _repository.Create(film);
        }

        public void UpdateFilm(int id, string title, string description, double duration, double grade)
        {
            Film film = new Film
            {
                Id = id,
                Title = title,
                Description = description,
                Duration = duration,
                Grade = grade
            };
            _repository.Update(film);
        }

        public void RemoveFilm(int id) => _repository.Delete(id);

        public bool SearchFilm(int id) => _repository.GetFilm(id) != null;
        

    }
}


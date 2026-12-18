using DataAccessLayer;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogical
{
    public class FilmBusinessService : IFilmBusinessService
    {
        private readonly IRepository<Film> _repository;

        public FilmBusinessService(IRepository<Film> repository)
        {
            _repository = repository;
        }

        public List<Film> GetAll() => _repository.GetList().ToList();

        public int GetFilmCount() => _repository.GetList().Count();

        public List<Film> TopMoviesDuration() =>_repository.GetList().OrderByDescending(f => f.Duration).ToList();

        public List<Film> TopMoviesGrade() =>_repository.GetList().OrderByDescending(f => f.Grade).ToList();

        public List<Film> SearchMoviesDescription(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return new List<Film>();
            string search = keyword.Trim().ToLower();
            return _repository.GetList().Where(f => f.Description.ToLower().Contains(search)).ToList();
        }

        public double AverageDuration()
        {

            List<Film> films = _repository.GetList().ToList();
            if (films.Count == 0)
            {
                return 0;
            }
            double sum = 0;
            foreach (Film film in films)
            {
                sum += film.Duration;
            }
            double average = sum / films.Count;
            return average;
        }

        public double GetAllTime() => _repository.GetList().Sum(f => f.Duration);
    }
}


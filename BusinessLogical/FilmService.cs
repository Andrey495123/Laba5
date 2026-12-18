using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogical
{
    public class FilmService : IFilmService
    {
       
        private readonly IFilmCrudService _crudService;
        private readonly IFilmBusinessService _businessService;

        
        public FilmService(IFilmCrudService crudService, IFilmBusinessService businessService)
        {
            _crudService = crudService;
            _businessService = businessService;
        }

        
        public void AddFilm(int id, string title, string description, double duration, double grade)
        {
            _crudService.AddFilm(id, title, description, duration, grade);
        }

        public void UpdateFilm(int id, string title, string description, double duration, double grade)
        {
            _crudService.UpdateFilm(id, title, description, duration, grade);
        }

        public void RemoveFilm(int id) => _crudService.RemoveFilm(id);

        public bool SearchFilm(int id) => _crudService.SearchFilm(id);

        
        public List<Film> GetAll() => _businessService.GetAll();

        public int GetFilmCount() => _businessService.GetFilmCount();

        public List<Film> TopMoviesDuration() => _businessService.TopMoviesDuration();

        public List<Film> TopMoviesGrade() => _businessService.TopMoviesGrade();

        public List<Film> SearchMoviesDescription(string keyword) => _businessService.SearchMoviesDescription(keyword);

        public double AverageDuration() => _businessService.AverageDuration();

        public double GetAllTime() => _businessService.GetAllTime();
    }
}